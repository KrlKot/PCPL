module Task2_3
let rec factorial x = 
    match x with
    | 0 -> 1
    | n -> factorial(x - 1) * x

let rec factorialAcc x acc = 
    match x with
    | 0 -> acc
    | n -> factorialAcc (n - 1) (n * acc)

printf "%i" (factorial 5)
printf "%i" (factorialAcc 5 1)