int counter = 0;

void SayHello()
{
    Console.WriteLine("Привет, мир!");
}

void Greet(string name)
{
    Console.WriteLine($"Привет, {name}!");
}

void PrintPersonInfo(string name, int age, string city)
{
    Console.WriteLine($"Имя: {name} Возраст: {age}  Город: {city}");
}

void PrintPerson(string name, int age = 18, string hobby = "Не указано")
{
    Console.WriteLine($"Имя: {name}, Возраст: {age}, Хобби: {hobby}");
}

int Square(int x)
{
    return x * x;
}

double Add(double a, double b) => a + b;
double Subtract(double a, double b) => a - b;
double Multiply(double a, double b) => a * b;
double Divide(double a, double b)
{
    if (b == 0)
    {
        Console.WriteLine("Ошибка: деление на ноль!");
        return 0;
    }
    return a / b;
}

void Increment()
{
    counter++;
}

SayHello();
SayHello();
SayHello();

Greet("Саша");
Greet("Ярослав");
Greet("Анна");

PrintPersonInfo("Егор", 15, "Москва");
PrintPersonInfo("Мария", 22, "Санкт-Петербург");

PrintPerson("Алексей", 25, "Программирование");
PrintPerson("Ольга");

Console.WriteLine($"Квадрат числа 6: {Square(6)}");

Console.Write("Введите первое число: ");
double num1 = double.Parse(Console.ReadLine()!);

Console.Write("Введите второе число: ");
double num2 = double.Parse(Console.ReadLine()!);

Console.Write("Введите операцию (+, -, *, /): ");
string op = Console.ReadLine()!;

double calcResult = op switch
{
    "+" => Add(num1, num2),
    "-" => Subtract(num1, num2),
    "*" => Multiply(num1, num2),
    "/" => Divide(num1, num2),
    _ => 0
};
Console.WriteLine($"Результат: {calcResult}");

Increment();
Console.WriteLine(counter);
Increment();
Console.WriteLine(counter);
Increment();
Console.WriteLine(counter);
