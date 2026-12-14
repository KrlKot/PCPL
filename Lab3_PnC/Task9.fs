module Task9
let rec GetSquaresIf (arr : int list) =
    if arr.IsEmpty then
        []
    else
        (arr.Head * arr.Head) :: GetSquaresIf arr.Tail

let rec GetSquaresMatch = function
    | [] -> []
    | a -> (a.Head * a.Head) :: GetSquaresMatch a.Tail