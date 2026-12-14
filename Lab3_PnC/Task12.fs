module Task12

let ArrFilterSum arr =
    arr
    |> (
        List.filter (fun x -> x % 2 = 0) 
        >> List.sum
    )
    
let ArrFilterSumFold arr = 
    arr 
    |> (
        List.filter (fun x -> x % 2 = 0) 
        >> List.fold (fun acc x -> acc + x) 0
    )

let ZipFilteredArrs arr =
    let arr1 = 
        List.filter (fun x -> x % 2 = 0) >> List.sort
    let arr2 = 
        List.filter (fun x -> x % 2 <> 0) >> List.sort

    let evens = arr |> arr1
    let odds = arr |> arr2
    List.zip evens odds