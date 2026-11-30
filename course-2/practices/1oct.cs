using System;

// === Задание 1: Арифметические операции над переменными ===
Console.WriteLine("=== Задание 1: Арифметические операции ===");
int a = 12;
int b = 5;

Console.WriteLine($"Числа: a = {a}, b = {b}");
Console.WriteLine($"Сумма: {a + b}");
Console.WriteLine($"Разность: {a - b}");
Console.WriteLine($"Произведение: {a * b}");
Console.WriteLine($"Частное: {(double)a / b}");
Console.WriteLine($"Остаток от деления: {a % b}");
Console.WriteLine();

// === Задание 2: Работа с вводом/выводом в консоль ===
Console.WriteLine("=== Задание 2: Приветствие ===");
Console.Write("Введите ваше имя: ");
string? name = Console.ReadLine();
Console.WriteLine($"Привет, {name}!");
Console.WriteLine();

// === Задание 3: Сумма двух чисел ===
Console.WriteLine("=== Задание 3: Сумма двух чисел ===");
Console.Write("Введите первое число: ");
double num1 = double.Parse(Console.ReadLine()!);
Console.Write("Введите второе число: ");
double num2 = double.Parse(Console.ReadLine()!);

double sum = num1 + num2;
Console.WriteLine($"Сумма чисел: {sum}");
Console.WriteLine();

// === Задание 4: Расчет площади прямоугольника ===
Console.WriteLine("=== Задание 4: Площадь прямоугольника ===");
Console.Write("Введите ширину прямоугольника: ");
double width = double.Parse(Console.ReadLine()!);
Console.Write("Введите длину прямоугольника: ");
double height = double.Parse(Console.ReadLine()!);

double area = width * height;
Console.WriteLine($"Площадь прямоугольника: {area}");
Console.WriteLine();

// === Задание 5: Конвертер температуры ===
Console.WriteLine("=== Задание 5: Конвертер температуры ===");
Console.Write("Введите температуру в градусах Цельсия: ");
double celsius = double.Parse(Console.ReadLine()!);

double fahrenheit = celsius * 9.0 / 5 + 32;
Console.WriteLine($"Температура по Фаренгейту: {fahrenheit}");
Console.WriteLine();

// === Задание 6: Среднее арифметическое трёх чисел ===
Console.WriteLine("=== Задание 6: Среднее арифметическое трёх чисел ===");
Console.Write("Введите первое число: ");
double n1 = double.Parse(Console.ReadLine()!);
Console.Write("Введите второе число: ");
double n2 = double.Parse(Console.ReadLine()!);
Console.Write("Введите третье число: ");
double n3 = double.Parse(Console.ReadLine()!);

double average = (n1 + n2 + n3) / 3;
Console.WriteLine($"Среднее арифметическое введённых чисел равно {average}");
Console.WriteLine();

// === Задание 7: Калькулятор ===
Console.WriteLine("=== Задание 7: Калькулятор ===");
Console.Write("Введите первое число: ");
double x = double.Parse(Console.ReadLine()!);
Console.Write("Введите второе число: ");
double y = double.Parse(Console.ReadLine()!);

Console.WriteLine($"Сумма: {x + y}");
Console.WriteLine($"Разность: {x - y}");
Console.WriteLine($"Произведение: {x * y}");
Console.WriteLine($"Частное: {x / y}");
