namespace GameOfLife.Core

/// ─────────────────────────────────────────────────────────────
///  КОНЕЧНЫЙ АВТОМАТ (FSM) симуляции.
///
///  Состояния:  Idle ──Start──▶ Running ──Pause──▶ Paused
///                 ▲                │    ◀─Resume──── │
///                 └───── Reset ────┴─────────────────┘
///
///  Автомат полностью чистый: transition : данные + событие -> новые данные + команды.
///  "Команды" — это то, что автомат приказывает сделать движку (включить таймер,
///  запустить параллельный расчёт, опубликовать состояние для GUI).
///
///  JobId — номер задания на расчёт. Каждое событие Tick/StepOnce/Reset
///  увеличивает его; рабочий поток возвращает результат со своим номером,
///  и устаревшие результаты (например, после Reset) автоматически отбрасываются.
/// ─────────────────────────────────────────────────────────────

type EngineState =
    | Idle      // поле готово, симуляция не запущена
    | Running   // поколения считаются автоматически (таймер + параллельный расчёт)
    | Paused    // пауза: можно делать одиночные шаги и рисовать клетки мышью

/// События (входные сообщения автомата)
type EngineEvent =
    | Start
    | Pause
    | Resume
    | StepOnce
    | Reset
    | Randomize
    | Tick                                  // импульс внутреннего таймера
    | GenerationComputed of jobId: int64 * Grid   // результат из рабочего потока
    | ToggleCell of x: int * y: int         // клик мышью по полю
    | SetSpeed of intervalMs: int           // скорость (мс между поколениями)

/// Команды автомата "наружу" (эффекты)
type EngineCommand =
    | StartTimer of intervalMs: int
    | StopTimer
    | ComputeGenerationAsync of jobId: int64  // запустить расчёт в пуле потоков
    | PublishState                            // отправить снимок состояния в GUI

/// Полные данные автомата
type EngineData =
    { State: EngineState
      Grid: Grid
      Generation: int64
      IntervalMs: int
      JobId: int64 }

module Fsm =

    let initial grid =
        { State = Idle
          Grid = grid
          Generation = 0L
          IntervalMs = 100
          JobId = 0L }

    /// Ядро конечного автомата: чистая функция переходов.
    let transition (data: EngineData) (e: EngineEvent) : EngineData * EngineCommand list =
        match data.State, e with

        // ── переходы между состояниями ──────────────────────────
        | Idle, Start ->
            { data with State = Running },
            [ StartTimer data.IntervalMs; PublishState ]

        | Running, Pause ->
            { data with State = Paused },
            [ StopTimer; PublishState ]

        | Paused, Resume ->
            { data with State = Running },
            [ StartTimer data.IntervalMs; PublishState ]

        | _, Reset ->
            // JobId+1 инвалидирует результат расчёта, который ещё летит из потока
            { data with State = Idle
                        Grid = Grid.clear data.Grid
                        Generation = 0L
                        JobId = data.JobId + 1L },
            [ StopTimer; PublishState ]

        | _, Randomize ->
            let rnd = System.Random()
            { data with Grid = Grid.randomize rnd 0.28 data.Grid
                        Generation = 0L
                        JobId = data.JobId + 1L },
            [ PublishState ]

        // ── одиночный шаг (работает в любом состоянии) ──────────
        | _, StepOnce ->
            let jobId = data.JobId + 1L
            { data with JobId = jobId },
            [ ComputeGenerationAsync jobId ]

        // ── рабочий ход симуляции ───────────────────────────────
        | Running, Tick ->
            // таймер тикает -> приказываем движку посчитать поколение в другом потоке
            let jobId = data.JobId + 1L
            { data with JobId = jobId },
            [ ComputeGenerationAsync jobId ]

        // результат пришёл из рабочего потока и СОВПАДАЕТ с текущим заданием
        | _, GenerationComputed (jobId, g) when jobId = data.JobId ->
            { data with Grid = g; Generation = data.Generation + 1L },
            [ PublishState ]

        // устаревший результат (был Reset/новый шаг) — отбрасываем
        | _, GenerationComputed _ ->
            data, []

        // ── ручное редактирование поля (только не во время работы) ──
        | (Idle | Paused), ToggleCell (x, y) ->
            { data with Grid = Grid.toggle data.Grid x y },
            [ PublishState ]

        // ── скорость ────────────────────────────────────────────
        | Running, SetSpeed ms ->
            { data with IntervalMs = ms },
            [ StartTimer ms; PublishState ]

        | _, SetSpeed ms ->
            { data with IntervalMs = ms },
            [ PublishState ]

        // ── все остальные комбинации состояние не меняют ────────
        | _, _ ->
            data, []
