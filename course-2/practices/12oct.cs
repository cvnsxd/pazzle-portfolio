for (int i = 1; i <= 30; i++)
{
    Console.Write(i + " ");
}
Console.WriteLine();

int sum = 0;
for (int i = 1; i <= 100; i++)
{
    sum += i;
}
Console.WriteLine($"Сумма чисел от 1 до 100: {sum}");

Random rnd = new Random();
int secret = rnd.Next(1, 11);
int guess = 0;
while (guess != secret)
{
    Console.Write("Угадайте число от 1 до 10: ");
    guess = int.Parse(Console.ReadLine()!);
}
Console.WriteLine("Вы угадали!");

string? password;
do
{
    Console.Write("Введите пароль: ");
    password = Console.ReadLine();
} while (password != "1234");
Console.WriteLine("Пароль принят.");

string[] cities = { "Москва", "Санкт-Петербург", "Новокузнецк", "Казань", "Новосибирск" };
foreach (string city in cities)
{
    Console.WriteLine(city);
}

for (int i = 1; i <= 20; i++)
{
    if (i % 2 != 0)
    {
        continue;
    }
    Console.Write(i + " ");
}
Console.WriteLine();

int attempts = 0;
bool accessGranted = false;
while (attempts < 3)
{
    Console.Write("Введите пароль (максимум 3 попытки): ");
    string? inputPassword = Console.ReadLine();
    attempts++;

    if (inputPassword == "1234")
    {
        Console.WriteLine("Доступ разрешён");
        accessGranted = true;
        break;
    }
}
if (!accessGranted)
{
    Console.WriteLine("Доступ запрещён");
}

for (int i = 1; i <= 5; i++)
{
    for (int j = 1; j <= 5; j++)
    {
        Console.Write($"{i * j,3}");
    }
    Console.WriteLine();
}

int[] numbers = { 4, 8, 15, 16, 23, 42, 8, 9, 10 };
bool hasDuplicates = false;
for (int i = 0; i < numbers.Length; i++)
{
    for (int j = i + 1; j < numbers.Length; j++)
    {
        if (numbers[i] == numbers[j])
        {
            hasDuplicates = true;
            break;
        }
    }
    if (hasDuplicates)
    {
        break;
    }
}
if (hasDuplicates)
{
    Console.WriteLine("Есть дубликаты");
}
else
{
    Console.WriteLine("Все элементы уникальны");
}

string[] names = { "Алексей", "Мария", "Иван", "Елена", "Дмитрий", "Анна" };
int[] scores = { 120, 340, 290, 410, 180, 390 };

int maxScore = scores[0];
string leaderName = names[0];

for (int i = 1; i < scores.Length; i++)
{
    if (scores[i] > maxScore)
    {
        maxScore = scores[i];
        leaderName = names[i];
    }
}
Console.WriteLine($"Лидер: {leaderName}, счёт: {maxScore}");
