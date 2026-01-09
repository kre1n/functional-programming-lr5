// Программа для демонстрации работы функций из Lab5

open Lab5

[<EntryPoint>]
let main argv =
    printfn "=== Лабораторная работа №5: Функциональное программирование ===\n"
    
    // Демонстрация базовых операций
    printfn "--- Базовые математические операции ---"
    printfn "Сложение: 5.0 + 3.0 = %f" (add 5.0 3.0)
    printfn "Вычитание: 10.0 - 4.0 = %f" (subtract 10.0 4.0)
    printfn "Умножение: 7.0 * 6.0 = %f" (multiply 7.0 6.0)
    printfn "Деление: 15.0 / 3.0 = %f" (divide 15.0 3.0)
    printfn ""
    
    // Демонстрация факториала
    printfn "--- Рекурсивная функция факториала ---"
    printfn "Факториал 0 = %d" (factorial 0)
    printfn "Факториал 1 = %d" (factorial 1)
    printfn "Факториал 5 = %d" (factorial 5)
    printfn "Факториал 10 = %d" (factorial 10)
    printfn ""
    
    // Демонстрация каррирования
    printfn "--- Каррирование и специализированные функции ---"
    printfn "addTen(5.0) = %f" (addTen 5.0)
    printfn "double(8.0) = %f" (double 8.0)
    printfn "divideByFive'(20.0) = %f" (divideByFive' 20.0)
    printfn "subtractThree(10.0) = %f" (subtractThree 10.0)
    printfn ""
    
    // Дополнительные примеры каррирования
    printfn "--- Дополнительные примеры каррирования ---"
    let addFive = createAdder 5.0
    let multiplyByThree = createMultiplier 3.0
    printfn "addFive(10.0) = %f" (addFive 10.0)
    printfn "multiplyByThree(4.0) = %f" (multiplyByThree 4.0)
    printfn ""
    
    0 // код возврата

