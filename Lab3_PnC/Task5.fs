module Task5
let SumOfThreeCurried x y z f =
    f x y z

let SumOfThreeTuple (x, y, z, f) =
    f x y z