[<EntryPoint>]
let main argv = 
    printfn "%A" (Task1.Func1 1 2 3)

    printfn "%i" (Task2_3.factorial 5)
    printfn "%i" (Task2_3.factorialAcc 5 1)

    printfn "%i" (Task4.Start [1; 2; 10; 3; 4; 0; 5] 0)

    printfn "%d" (Task5.SumOfThreeCurried 1 2 3 (fun a b c -> a + b + c))
    printfn "%d" (Task5.SumOfThreeTuple (4, 5, 6, fun a b c -> a + b + c))
    
    printfn "%A" (Task6.GetTuple 1 2 "s")

    printfn "%A" (Task7.addThree 1 2 3)
    printfn "%A" (Task7.addThree 1.0 2.5 3.3)
    printfn "%A" (Task7.addThree "a" "b" "c")

    let input = [2; 3; 1; 4; 8; 10; 9; 7; 6; 5]
    let result = [for x in input do if x % 2 = 0 then (x, x*x, x*x*x)]
    printfn "%A" result

    printfn "%A" (Task9.GetSquaresIf input)
    printfn "%A" (Task9.GetSquaresMatch input)

    printfn "%i" (Task10.ArrFilterSum input)
    printfn "%i" (Task10.ArrFilterSumFold input)
    printfn "%A" (Task10.ZipFilteredArrs input)

    printfn "%i" (Task11.ArrFilterSum input)
    printfn "%i" (Task11.ArrFilterSumFold input)
    printfn "%A" (Task11.ZipFilteredArrs input)

    printfn "%i" (Task12.ArrFilterSum input)
    printfn "%i" (Task12.ArrFilterSumFold input)
    printfn "%A" (Task12.ZipFilteredArrs input)
    0