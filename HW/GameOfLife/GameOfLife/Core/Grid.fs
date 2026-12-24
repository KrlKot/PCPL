namespace GameOfLife.Core

/// Игровое поле: двумерная сетка клеток, хранится в плоском массиве bool
/// (быстрый доступ, легко распараллелить по строкам).
type Grid =
    { Width: int
      Height: int
      Cells: bool[] }

module Grid =

    let create width height =
        { Width = width
          Height = height
          Cells = Array.zeroCreate (width * height) }

    let inline index (g: Grid) x y = y * g.Width + x

    let get (g: Grid) x y = g.Cells.[index g x y]

    let set (g: Grid) x y value =
        let cells = Array.copy g.Cells
        cells.[index g x y] <- value
        { g with Cells = cells }

    let toggle (g: Grid) x y =
        if x >= 0 && x < g.Width && y >= 0 && y < g.Height then
            set g x y (not (get g x y))
        else
            g

    /// Случайное заполнение поля с заданной плотностью (0.0 .. 1.0)
    let randomize (rnd: System.Random) density (g: Grid) =
        let cells =
            Array.init (g.Width * g.Height) (fun _ -> rnd.NextDouble() < density)
        { g with Cells = cells }

    let clear (g: Grid) =
        { g with Cells = Array.zeroCreate (g.Width * g.Height) }

    let aliveCount (g: Grid) =
        g.Cells |> Array.sumBy (fun c -> if c then 1 else 0)
