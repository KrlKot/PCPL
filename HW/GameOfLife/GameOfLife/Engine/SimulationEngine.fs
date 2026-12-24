namespace GameOfLife.Engine

open System
open System.Threading
open GameOfLife.Core

/// Движок симуляции.
///
/// МНОГОПОТОЧНАЯ АРХИТЕКТУРА (3 уровня потоков):
///   1. UI-поток WPF            — рисует поле, принимает клики/кнопки, только Post-ит события;
///   2. Поток MailboxProcessor  — единственный "владелец" состояния конечного автомата.
///                                Все события обрабатываются последовательно => гонок данных нет;
///   3. Рабочие потоки пула     — Async.Start + Parallel.For внутри Rules.nextGeneration
///                                считают новое поколение на всех ядрах процессора.
type SimulationEngine(initialGrid: Grid) =

    /// Событие для GUI: новый снимок состояния автомата
    let stateChanged = new Event<EngineData>()

    /// Источник отмены для таймера (поле уровня класса, чтобы Dispose мог его погасить)
    let mutable timerCts: CancellationTokenSource option = None

    let mailbox =
        MailboxProcessor<EngineEvent>.Start (fun inbox ->

            // флаг "прямо сейчас идёт расчёт поколения в рабочем потоке".
            // Живёт внутри замыкания mailbox => доступен только его потоку => гонок нет.
            let mutable computing = false

            // ── исполнители команд автомата ─────────────────────
            let stopTimer () =
                timerCts |> Option.iter (fun c -> c.Cancel(); c.Dispose())
                timerCts <- None

            let startTimer (intervalMs: int) =
                stopTimer ()
                let c = new CancellationTokenSource()
                timerCts <- Some c
                // таймер живёт в отдельной асинхронной задаче и шлёт Tick в mailbox
                Async.Start(
                    async {
                        try
                            while true do
                                do! Async.Sleep intervalMs
                                inbox.Post Tick
                        with
                        | :? OperationCanceledException -> ()
                        | :? ObjectDisposedException -> ()
                    },
                    c.Token)

            let execCommand (data: EngineData) (cmd: EngineCommand) =
                match cmd with
                | StartTimer ms -> startTimer ms
                | StopTimer -> stopTimer ()
                | ComputeGenerationAsync jobId ->
                    // защита от "шторма": не запускаем новый расчёт, пока предыдущий не завершён
                    if not computing then
                        computing <- true
                        let grid = data.Grid
                        // тяжёлый расчёт уходит В ДРУГОЙ ПОТОК (внутри — Parallel.For по ядрам)
                        Async.Start (async {
                            let next = Rules.nextGeneration grid
                            inbox.Post (GenerationComputed (jobId, next)) })
                | PublishState -> stateChanged.Trigger data

            // ── главный цикл автомата ───────────────────────────
            let rec loop (data: EngineData) =
                async {
                    let! e = inbox.Receive ()

                    // результат вернулся из рабочего потока — можно считать следующий
                    match e with
                    | GenerationComputed _ -> computing <- false
                    | _ -> ()

                    let data', cmds = Fsm.transition data e
                    for cmd in cmds do
                        execCommand data' cmd

                    return! loop data'
                }

            loop (Fsm.initial initialGrid))

    /// Подписка GUI на изменения состояния
    member _.StateChanged = stateChanged.Publish

    /// Отправить событие конечному автомату (потокобезопасно, неблокирующе)
    member _.Post event = mailbox.Post event

    interface IDisposable with
        member _.Dispose () =
            timerCts |> Option.iter (fun c -> c.Cancel())
            (mailbox :> IDisposable).Dispose ()
