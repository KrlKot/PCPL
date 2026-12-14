module Task10

let ArrFilterSum arr = 
    List.sum (List.filter (fun x -> x % 2 = 0) arr)
    
let ArrFilterSumFold arr =
    List.fold (fun acc x -> acc + x) 0 (List.filter (fun x -> x % 2 = 0) arr)

let ZipFilteredArrs arr =
     let arr1 = List.sort (List.filter (fun x -> x % 2 = 0) arr)
     let arr2 = List.sort (List.filter (fun x -> x % 2 <> 0) arr)
     List.zip arr1 arr2