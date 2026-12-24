namespace GameOfLife.Gui

open System
open System.Windows

module Program =

    /// Точка входа WPF-приложения.
    /// ВАЖНО: этот файл должен быть ПОСЛЕДНИМ в списке Compile в .fsproj.
    [<STAThread>]
    [<EntryPoint>]
    let main _ =
        let app = Application()
        app.Run(MainWindow())
