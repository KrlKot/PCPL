module Task11

let ArrFilterSum arr =
    arr
    |> List.filter (fun x -> x % 2 = 0)
    |> List.sum
    
let ArrFilterSumFold arr =
    arr
    |> List.filter (fun x -> x % 2 = 0)
    |> List.fold (fun acc x -> acc + x) 0

let ZipFilteredArrs arr =
    let arr1 =
        arr
        |> List.filter (fun x -> x % 2 = 0)
        |> List.sort
    let arr2 =
        arr
        |> List.filter (fun x -> x % 2 <> 0)
        |> List.sort
    List.zip arr1 arr2