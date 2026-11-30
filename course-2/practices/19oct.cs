using System;

namespace Practice19Oct
{
    class Program
    {
        static int Factorial(int n)
        {
            if (n <= 1)
                return 1;
            return n * Factorial(n - 1);
        }

        static int Fibonacci(int n)
        {
            if (n <= 0)
                return 0;
            if (n == 1)
                return 1;
            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }

        static int Sum(int n)
        {
            if (n <= 0)
                return 0;
            return n + Sum(n - 1);
        }

        static void CountDown(int n)
        {
            if (n <= 0)
                return;
            Console.WriteLine(n);
            CountDown(n - 1);
        }

        static void Main(string[] args)
        {
            Console.WriteLine($"Factorial(3) = {Factorial(3)}");
            Console.WriteLine($"Factorial(5) = {Factorial(5)}");
            Console.WriteLine($"Factorial(7) = {Factorial(7)}");

            for (int i = 0; i < 10; i++)
            {
                Console.Write(Fibonacci(i) + " ");
            }
            Console.WriteLine();

            Console.WriteLine($"Sum(5) = {Sum(5)}");

            Console.Write("Введите число: ");
            int dayNumber = int.Parse(Console.ReadLine()!);
            switch (dayNumber)
            {
                case 1:
                    Console.WriteLine("Результат: Понедельник");
                    break;
                case 2:
                    Console.WriteLine("Результат: Вторник");
                    break;
                case 3:
                    Console.WriteLine("Результат: Среда");
                    break;
                case 4:
                    Console.WriteLine("Результат: Четверг");
                    break;
                case 5:
                    Console.WriteLine("Результат: Пятница");
                    break;
                case 6:
                    Console.WriteLine("Результат: Суббота");
                    break;
                case 7:
                    Console.WriteLine("Результат: Воскресенье");
                    break;
                default:
                    Console.WriteLine("Некорректный номер дня недели");
                    break;
            }

            Console.Write("Введите первое число: ");
            double a = double.Parse(Console.ReadLine()!);
            Console.Write("Введите второе число: ");
            double b = double.Parse(Console.ReadLine()!);
            Console.Write("Введите знак операции (+, -, *, /): ");
            string op = Console.ReadLine()!;

            switch (op)
            {
                case "+":
                    Console.WriteLine($"Результат: {a + b}");
                    break;
                case "-":
                    Console.WriteLine($"Результат: {a - b}");
                    break;
                case "*":
                    Console.WriteLine($"Результат: {a * b}");
                    break;
                case "/":
                    if (b == 0)
                        Console.WriteLine("Ошибка: деление на ноль!");
                    else
                        Console.WriteLine($"Результат: {a / b}");
                    break;
                default:
                    Console.WriteLine("Ошибка: неизвестная операция!");
                    break;
            }

            Console.Write("Введите положительное число для обратного отсчёта: ");
            int start = int.Parse(Console.ReadLine()!);
            if (start > 0)
            {
                CountDown(start);
            }
            else
            {
                Console.WriteLine("Число должно быть положительным.");
            }
        }
    }
}
