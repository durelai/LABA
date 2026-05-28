using System;

namespace Lab3Calculator
{
    class Program
    {
        // Переменные для хранения чисел A и B
        static double a = 0;
        static double b = 0;

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n--- МЕНЮ ВЫБОРА ---");
                Console.WriteLine($"Текущие значения: A = {a}, B = {b}");
                Console.WriteLine("1. Ввести А");
                Console.WriteLine("2. Ввести В");
                Console.WriteLine("3. Выполнить операцию '+'");
                Console.WriteLine("4. Выполнить операцию '-'");
                Console.WriteLine("5. Выполнить операцию '*'");
                Console.WriteLine("6. Выполнить операцию '/'");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите пункт меню: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": InputA(); break;
                    case "2": InputB(); break;
                    case "3": OperationPlus(); break;
                    case "4": OperationMinus(); break;
                    case "5": OperationMultiply(); break;
                    case "6": OperationDivide(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный пункт!"); break;
                }
            }
        }

        static void InputA()
        {
            Console.Write("Введите значение для A: ");
            a = Convert.ToDouble(Console.ReadLine());
        }
        static void InputA()
        {
            Console.Write("Введите значение для A: ");
            a = Convert.ToDouble(Console.ReadLine());
        }
        static void OperationPlus()
        {
            double result = a + b;
            Console.WriteLine($"Результат: {a} + {b} = {result}");
        }
        static void OperationMinus()
        {
            double result = a - b;
            Console.WriteLine($"Результат: {a} - {b} = {result}");
        }
        static void OperationMultiply()
        {
            double result = a * b;
            Console.WriteLine($"Результат: {a} * {b} = {result}");
        }
        static void OperationDivide()
        {
            if (b == 0)
            {
                Console.WriteLine("Ошибка: Деление на ноль невозможно!");
            }
            else
            {
                double result = a / b;
                Console.WriteLine($"Результат: {a} / {b} = {result}");
            }
        }
    }
}