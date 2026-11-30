int number = 10;

if (number > 0)
{
    Console.WriteLine("Число положительное");
}
else if (number < 0)
{
    Console.WriteLine("Число отрицательное");
}
else
{
    Console.WriteLine("Число равно нулю");
}

Console.WriteLine();

Console.Write("Введите ваш возраст: ");
int age = int.Parse(Console.ReadLine()!);

if (age >= 18)
{
    Console.WriteLine("Вы совершеннолетний");
}
else
{
    Console.WriteLine("Вы несовершеннолетний");
}

Console.WriteLine();

int num = 7;

if (num % 2 == 0)
{
    Console.WriteLine("Число чётное");
}
else
{
    Console.WriteLine("Число нечётное");
}

Console.WriteLine();

int a = 5, b = -2;

if (a > 0 && b > 0)
{
    Console.WriteLine("Оба числа положительные");
}

if (a > 0 || b > 0)
{
    Console.WriteLine("Хотя бы одно число положительное");
}

if (!(a > 0))
{
    Console.WriteLine("a не положительное");
}

Console.WriteLine();

Console.Write("Введите оценку ученика: ");
int grade = int.Parse(Console.ReadLine()!);

string gradeResult = grade switch
{
    < 3 => "Неудовлетворительно",
    3 => "Удовлетворительно",
    4 => "Хорошо",
    5 => "Отлично",
    _ => "Некорректная оценка"
};

Console.WriteLine(gradeResult);

Console.WriteLine();

int min = 10;
int max = 100;

Console.Write("Введите число: ");
int x = int.Parse(Console.ReadLine()!);

if (x >= min && x <= max)
{
    Console.WriteLine("Число в диапазоне.");
}
else
{
    Console.WriteLine("Число вне диапазона.");
}

Console.WriteLine();

Console.Write("Введите первую сторону: ");
double side1 = double.Parse(Console.ReadLine()!);

Console.Write("Введите вторую сторону: ");
double side2 = double.Parse(Console.ReadLine()!);

Console.Write("Введите третью сторону: ");
double side3 = double.Parse(Console.ReadLine()!);

if (side1 == side2 && side2 == side3)
{
    Console.WriteLine("Треугольник равносторонний");
}
else if (side1 == side2 || side1 == side3 || side2 == side3)
{
    Console.WriteLine("Треугольник равнобедренный");
}
else
{
    Console.WriteLine("Треугольник разносторонний");
}

Console.WriteLine();

Console.Write("Введите сумму покупки (руб.): ");
double amount = double.Parse(Console.ReadLine()!);

double discount = amount switch
{
    >= 5000 => 0.10,
    >= 2000 and <= 4999 => 0.05,
    _ => 0.0
};

double finalAmount = amount - (amount * discount);
Console.WriteLine($"Итоговая сумма к оплате: {finalAmount} руб.");
