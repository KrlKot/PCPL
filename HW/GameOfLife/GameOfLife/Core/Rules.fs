namespace GameOfLife.Core

open System.Threading.Tasks

/// Классические правила "Игры жизни" Конвея + многопоточное вычисление поколения.
module Rules =

    /// Подсчёт живых соседей (поле тороидальное: края "склеены").
    let countNeighbors (g: Grid) x y =
        let w = g.Width
        let h = g.Height
        let mutable n = 0
        for dy in -1..1 do
            for dx in -1..1 do
                if not (dx = 0 && dy = 0) then
                    let nx = (x + dx + w) % w
                    let ny = (y + dy + h) % h
                    if g.Cells.[ny * w + nx] then n <- n + 1
        n

    /// Вычисление следующего поколения.
    /// МНОГОПОТОЧНОСТЬ: строки поля распределяются по ядрам процессора
    /// через Parallel.For — каждое ядро независимо считает свою полосу строк.
    let nextGeneration (g: Grid) : Grid =
        let w = g.Width
        let h = g.Height
        let src = g.Cells
        let dst = Array.zeroCreate (w * h)

        Parallel.For(0, h, fun y ->
            let rowBase = y * w
            for x in 0 .. w - 1 do
                let alive = src.[rowBase + x]
                let n = countNeighbors g x y
                dst.[rowBase + x] <-
                    if alive then
                        // живая клетка выживает при 2 или 3 соседях
                        n = 2 || n = 3
                    else
                        // мёртвая оживает ровно при 3 соседях
                        n = 3)
        |> ignore

        { g with Cells = dst }
