module Task1
let Func1 x y z = (x, y, z)
let Func2 (x, y, z) = (x, y, z)
printf "%A" (Func1 2 3 4)
