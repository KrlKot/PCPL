module Task4
let rec Start input acc =
   match input with
   | [] -> End acc
   | head :: tail ->
        match head with
        | n when n <= 0 -> End acc
        | n when n < 10 -> Start tail (acc + n)
        | n when n >= 10 -> Process tail acc
    
and Process input acc =
   match input with
   | [] -> End acc
   | head :: tail ->
        match head with
        | n when n <= 0 -> End acc
        | n -> Process tail (acc + n * 2)

and End acc =
    acc