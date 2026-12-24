namespace GameOfLife.Gui

open System
open System.Windows
open System.Windows.Controls
open System.Windows.Input
open System.Windows.Media
open System.Windows.Media.Imaging
open GameOfLife.Core
open GameOfLife.Engine

/// Главное окно. GUI построен целиком из F#-кода (без XAML).
/// Рендеринг поля — через WriteableBitmap (быстрая попиксельная отрисовка).
type MainWindow() as this =
    inherit Window()

    // ── геометрия поля ──────────────────────────────────────────
    let cellSize = 6          // пикселей на клетку
    let gridW = 140           // клеток в ширину
    let gridH = 90            // клеток в высоту
    let bmpW = gridW * cellSize
    let bmpH = gridH * cellSize

    // ── цвета (формат Bgr32, целое вида 0xAARRGGBB) ─────────────
    let aliveColor = 0xFF2ECC71   // живой — изумрудный
    let deadColor  = 0xFF1B2129   // мёртвый — тёмно-серый
    let gridColor  = 0xFF0E1116   // линии сетки — почти чёрный

    // ── движок (конечный автомат + потоки) ──────────────────────
    let engine = new SimulationEngine(Grid.create gridW gridH)

    // ── буфер пикселей и битмап ─────────────────────────────────
    let bmp = WriteableBitmap(bmpW, bmpH, 96.0, 96.0, PixelFormats.Bgr32, null)
    let pixels = Array.create (bmpW * bmpH) gridColor

    let render (g: Grid) =
        for cy in 0 .. gridH - 1 do
            for cx in 0 .. gridW - 1 do
                let color = if g.Cells.[cy * gridW + cx] then aliveColor else deadColor
                let x0 = cx * cellSize
                let y0 = cy * cellSize
                // клетка занимает (cellSize-1) пикселей, 1 пиксель остаётся под сетку
                for py in y0 .. y0 + cellSize - 2 do
                    let rowBase = py * bmpW
                    for px in x0 .. x0 + cellSize - 2 do
                        pixels.[rowBase + px] <- color
        bmp.WritePixels(Int32Rect(0, 0, bmpW, bmpH), pixels, bmpW * 4, 0)

    // ── текущий снимок состояния (обновляется из события движка) ─
    let mutable currentData = Fsm.initial (Grid.create gridW gridH)

    // ── вспомогательные функции создания контролов ──────────────
    let mkButton text =
        let b = Button(Content = box text,
                       Margin = Thickness 4.0,
                       Padding = Thickness(12.0, 5.0, 12.0, 5.0),
                       VerticalAlignment = VerticalAlignment.Center)
        b

    let mkLabel text =
        TextBlock(Text = text,
                  Foreground = Brushes.WhiteSmoke,
                  Margin = Thickness(10.0, 0.0, 10.0, 0.0),
                  VerticalAlignment = VerticalAlignment.Center,
                  FontFamily = FontFamily "Consolas")

    // ── кнопки панели управления ────────────────────────────────
    let btnStartPause = mkButton "Старт"
    let btnStep       = mkButton "Шаг"
    let btnRandom     = mkButton "Случайно"
    let btnReset      = mkButton "Сброс"

    do
        btnStartPause.Click.Add (fun _ ->
            // кнопка реагирует по ТЕКУЩЕМУ СОСТОЯНИЮ конечного автомата
            match currentData.State with
            | Idle    -> engine.Post Start
            | Running -> engine.Post Pause
            | Paused  -> engine.Post Resume)

        btnStep.Click.Add   (fun _ -> engine.Post StepOnce)
        btnRandom.Click.Add (fun _ -> engine.Post Randomize)
        btnReset.Click.Add  (fun _ -> engine.Post Reset)

    // ── слайдер скорости (мс между поколениями) ─────────────────
    let speedSlider =
        Slider(Minimum = 10.0, Maximum = 500.0, Value = 100.0,
               Width = 150.0,
               IsSnapToTickEnabled = true, TickFrequency = 10.0,
               VerticalAlignment = VerticalAlignment.Center)
    do speedSlider.ValueChanged.Add (fun e -> engine.Post (SetSpeed (int e.NewValue)))

    // ── информационные метки ────────────────────────────────────
    let lblGeneration = mkLabel "Поколение: 0"
    let lblAlive      = mkLabel "Живых: 0"
    let lblState      = mkLabel "КА: Ожидание"
    let lblThreads    = mkLabel (sprintf "Потоков расчёта: до %d (ядер CPU)" Environment.ProcessorCount)
    let lblSpeed      = mkLabel "Скорость: 100 мс"

    // ── панель управления (сверху) ──────────────────────────────
    let toolbar =
        let sp = StackPanel(Orientation = Orientation.Horizontal,
                            Background = SolidColorBrush(Color.FromRgb(0x22uy, 0x28uy, 0x33uy)))
        sp.Children.Add btnStartPause |> ignore
        sp.Children.Add btnStep       |> ignore
        sp.Children.Add btnRandom     |> ignore
        sp.Children.Add btnReset      |> ignore
        sp.Children.Add (mkLabel "Интервал:") |> ignore
        sp.Children.Add speedSlider   |> ignore
        sp.Children.Add lblSpeed      |> ignore
        DockPanel.SetDock(sp, Dock.Top)
        sp

    // ── строка состояния (снизу) ────────────────────────────────
    let statusBar =
        let sp = StackPanel(Orientation = Orientation.Horizontal,
                            Background = SolidColorBrush(Color.FromRgb(0x22uy, 0x28uy, 0x33uy)),
                            Margin = Thickness(0.0, 4.0, 0.0, 0.0))
        sp.Children.Add lblGeneration |> ignore
        sp.Children.Add lblAlive      |> ignore
        sp.Children.Add lblState      |> ignore
        sp.Children.Add lblThreads    |> ignore
        DockPanel.SetDock(sp, Dock.Bottom)
        sp

    // ── игровое поле ────────────────────────────────────────────
    let fieldImage =
        Image(Source = bmp,
              Stretch = Stretch.None,
              SnapsToDevicePixels = true,
              HorizontalAlignment = HorizontalAlignment.Center,
              VerticalAlignment = VerticalAlignment.Center,
              Cursor = Cursors.Cross)

    // клик мышью —ToggleCell в автомат (работает в состояниях Idle/Paused)
    do
        fieldImage.MouseLeftButtonDown.Add (fun e ->
            let p = e.GetPosition fieldImage
            let cx = int p.X / cellSize
            let cy = int p.Y / cellSize
            if cx >= 0 && cx < gridW && cy >= 0 && cy < gridH then
                engine.Post (ToggleCell (cx, cy)))

    // ── корневая компоновка ─────────────────────────────────────
    let root =
        let dp = DockPanel()
        dp.Children.Add toolbar  |> ignore
        dp.Children.Add statusBar |> ignore
        dp.Children.Add fieldImage |> ignore   // заполняет оставшееся место
        dp

    // ── обработчик событий движка (вызывается из потока mailbox) ─
    let onStateChanged (data: EngineData) =
        this.Dispatcher.Invoke(Action (fun () ->
            currentData <- data
            render data.Grid
            lblGeneration.Text <- sprintf "Поколение: %d" data.Generation
            lblAlive.Text      <- sprintf "Живых: %d" (Grid.aliveCount data.Grid)
            lblState.Text      <-
                sprintf "КА: %s" (
                    match data.State with
                    | Idle    -> "Ожидание"
                    | Running -> "Работа"
                    | Paused  -> "Пауза")
            lblSpeed.Text <- sprintf "Скорость: %d мс" data.IntervalMs
            btnStartPause.Content <-
                box (match data.State with Running -> "Пауза" | _ -> "Старт")
            btnStep.IsEnabled <- data.State <> Running))

    do
        this.Title <- "Game of Life — F# • конечный автомат • многопоточность (.NET 10)"
        this.Width <- 920.0
        this.Height <- 700.0
        this.MinWidth <- float bmpW + 40.0
        this.MinHeight <- float bmpH + 140.0
        this.WindowStartupLocation <- WindowStartupLocation.CenterScreen
        this.Background <- SolidColorBrush(Color.FromRgb(0x14uy, 0x18uy, 0x1Duy))
        this.Content <- root

        // подписываемся на автомат, затем просим случайное стартовое поле
        engine.StateChanged.Add onStateChanged
        engine.Post Randomize

        this.Closed.Add (fun _ -> (engine :> IDisposable).Dispose ())
