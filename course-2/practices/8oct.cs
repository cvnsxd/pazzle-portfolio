int[] numbers = { 10, 25, 30, 45, 50 };
for (int i = 0; i < numbers.Length; i++)
{
    Console.WriteLine(numbers[i]);
}

int[] grades = { 5, 4, 3, 5, 4, 5 };
int sum = 0;
for (int i = 0; i < grades.Length; i++)
{
    sum += grades[i];
}
double average = (double)sum / grades.Length;
Console.WriteLine($"Среднее арифметическое: {average:F2}");

int[] randomNumbers = new int[8];
Random rnd = new Random();
for (int i = 0; i < randomNumbers.Length; i++)
{
    randomNumbers[i] = rnd.Next(1, 101);
}
int max = randomNumbers[0];
for (int i = 1; i < randomNumbers.Length; i++)
{
    if (randomNumbers[i] > max)
    {
        max = randomNumbers[i];
    }
}
Console.WriteLine($"Максимальное число: {max}");

int[] arr = { 12, 7, 4, 9, 20, 33, 8, 15, 2, 11 };
int evenCount = 0;
int oddCount = 0;
for (int i = 0; i < arr.Length; i++)
{
    if (arr[i] % 2 == 0)
    {
        evenCount++;
    }
    else
    {
        oddCount++;
    }
}
Console.WriteLine($"Чётных: {evenCount}, нечётных: {oddCount}");

string[] fruits = { "Яблоко", "Банан", "Апельсин", "Киви", "Манго" };
foreach (string fruit in fruits)
{
    Console.WriteLine(fruit);
}

int[,] matrix = new int[3, 3];
int value = 1;
for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 3; j++)
    {
        matrix[i, j] = value++;
    }
}
for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 3; j++)
    {
        Console.Write(matrix[i, j] + " ");
    }
    Console.WriteLine();
}

int[] weekGrades = { 5, 4, 2, 5, 3, 5, 2 };
int total = 0;
int fives = 0;
int twos = 0;
foreach (int grade in weekGrades)
{
    total += grade;
    if (grade == 5)
    {
        fives++;
    }
    else if (grade == 2)
    {
        twos++;
    }
}
double avgGrade = (double)total / weekGrades.Length;
Console.WriteLine($"Средний балл: {avgGrade:F2}");
Console.WriteLine($"Количество пятёрок: {fives}");
Console.WriteLine($"Количество двоек: {twos}");

int[] items = { 1, 2, 3, 4, 5 };
for (int i = 0; i < items.Length; i++)
{
    Console.Write(items[i] + " ");
}
Console.WriteLine();
for (int i = items.Length - 1; i >= 0; i--)
{
    Console.Write(items[i] + " ");
}
Console.WriteLine();
