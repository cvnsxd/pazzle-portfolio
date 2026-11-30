const double UsdRate = 0.0108;
const double EurRate = 0.0098;
const double CnyRate = 0.078;

Console.Write("Введите сумму в рублях: ");
double rub = double.Parse(Console.ReadLine()!);

Console.WriteLine("Выберите валюту (1 — Доллары, 2 — Евро, 3 — Юани):");
int currencyChoice = int.Parse(Console.ReadLine()!);

switch (currencyChoice)
{
    case 1:
        Console.WriteLine($"{rub} руб. = {rub * UsdRate:F2} $");
        break;
    case 2:
        Console.WriteLine($"{rub} руб. = {rub * EurRate:F2} €");
        break;
    case 3:
        Console.WriteLine($"{rub} руб. = {rub * CnyRate:F2} ¥");
        break;
    default:
        Console.WriteLine("Неизвестная валюта");
        break;
}

Console.Write("Введите текущий час (от 0 до 23): ");
int hour = int.Parse(Console.ReadLine()!);

if (hour >= 0 && hour <= 5)
{
    Console.WriteLine("Ночь");
}
else if (hour >= 6 && hour <= 11)
{
    Console.WriteLine("Утро");
}
else if (hour >= 12 && hour <= 17)
{
    Console.WriteLine("День");
}
else if (hour >= 18 && hour <= 23)
{
    Console.WriteLine("Вечер");
}
else
{
    Console.WriteLine("Некорректный ввод");
}

Console.Write("Введите число: ");
int nDigits = Math.Abs(int.Parse(Console.ReadLine()!));
int digitCount = nDigits == 0 ? 1 : 0;

while (nDigits > 0)
{
    nDigits /= 10;
    digitCount++;
}

Console.WriteLine($"Количество цифр: {digitCount}");

int[] nums = new int[5];
for (int i = 0; i < nums.Length; i++)
{
    Console.Write($"Введите число {i + 1}: ");
    nums[i] = int.Parse(Console.ReadLine()!);
}

int minVal = nums[0];
int maxVal = nums[0];

for (int i = 1; i < nums.Length; i++)
{
    if (nums[i] < minVal) minVal = nums[i];
    if (nums[i] > maxVal) maxVal = nums[i];
}

Console.WriteLine($"Минимум: {minVal}");
Console.WriteLine($"Максимум: {maxVal}");

Console.Write("Введите слово: ");
string word = Console.ReadLine()!.ToLower();
string vowelsList = "аеёиоуыэюя";
int vowels = 0;
int consonants = 0;

foreach (char ch in word)
{
    if (char.IsLetter(ch))
    {
        if (vowelsList.Contains(ch))
        {
            vowels++;
        }
        else
        {
            consonants++;
        }
    }
}

Console.WriteLine($"Гласных: {vowels}");
Console.WriteLine($"Согласных: {consonants}");

string[] questions =
{
    "Любите ли вы программировать? (1 — Да, 0 — Нет): ",
    "Работаете ли вы в команде? (1 — Да, 0 — Нет): ",
    "Хотите ли стать разработчиком? (1 — Да, 0 — Нет): "
};
int[] answers = new int[3];
int yesCount = 0;

for (int i = 0; i < questions.Length; i++)
{
    Console.Write(questions[i]);
    answers[i] = int.Parse(Console.ReadLine()!);
    if (answers[i] == 1)
    {
        yesCount++;
    }
}

Console.WriteLine($"Вы ответили \"Да\" на {yesCount} из 3 вопросов.");

Console.Write("Введите пароль: ");
string password = Console.ReadLine()!;
CheckPassword(password);

Console.Write("Введите n: ");
int pyramidN = int.Parse(Console.ReadLine()!);

for (int i = 1; i <= pyramidN; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write(j);
    }
    Console.WriteLine();
}

Console.Write("Введите число: ");
int sumN = int.Parse(Console.ReadLine()!);
Console.WriteLine($"Сумма цифр: {SumDigits(Math.Abs(sumN))}");

Console.Write("Введите количество дней: ");
int days = int.Parse(Console.ReadLine()!);
double[] temps = new double[days];

for (int i = 0; i < days; i++)
{
    Console.Write($"Температура за день {i + 1}: ");
    temps[i] = double.Parse(Console.ReadLine()!);
}

Console.WriteLine($"Средняя температура: {AverageTemp(temps):F1}");
Console.WriteLine($"Максимальная: {MaxTemp(temps):F1}");
Console.WriteLine($"Дней выше среднего: {CountAboveAverage(temps)}");

string[] playerNames = new string[10];
int[] playerScores = new int[10];
int playerCount = 0;
Random rnd = new Random();
bool isRunning = true;

while (isRunning)
{
    Console.WriteLine();
    Console.WriteLine("=== ИГРА: УГАДАЙ ЧИСЛО ===");
    Console.WriteLine("1) Начать игру");
    Console.WriteLine("2) Показать таблицу лидеров");
    Console.WriteLine("0) Выход");
    Console.Write("Выберите пункт: ");

    string? menuChoice = Console.ReadLine();

    switch (menuChoice)
    {
        case "1":
            Console.Clear();
            Console.Write("Введите имя игрока: ");
            string name = Console.ReadLine()!;
            int secret = rnd.Next(1, 51);
            int attempts = 0;

            while (true)
            {
                Console.Write("Введите число от 1 до 50: ");
                int guess = int.Parse(Console.ReadLine()!);
                attempts++;

                if (guess < secret)
                {
                    Console.WriteLine("Больше!");
                }
                else if (guess > secret)
                {
                    Console.WriteLine("Меньше!");
                }
                else
                {
                    Console.WriteLine($"Поздравляем, вы угадали число за {attempts} попыток!");
                    break;
                }
            }

            if (playerCount < 10)
            {
                playerNames[playerCount] = name;
                playerScores[playerCount] = attempts;
                playerCount++;
            }
            else
            {
                int worstIndex = 0;
                for (int i = 1; i < 10; i++)
                {
                    if (playerScores[i] > playerScores[worstIndex])
                    {
                        worstIndex = i;
                    }
                }

                if (attempts < playerScores[worstIndex])
                {
                    playerNames[worstIndex] = name;
                    playerScores[worstIndex] = attempts;
                }
            }
            break;

        case "2":
            for (int i = 0; i < playerCount - 1; i++)
            {
                for (int j = 0; j < playerCount - i - 1; j++)
                {
                    if (playerScores[j] > playerScores[j + 1])
                    {
                        int tempScore = playerScores[j];
                        playerScores[j] = playerScores[j + 1];
                        playerScores[j + 1] = tempScore;

                        string tempName = playerNames[j];
                        playerNames[j] = playerNames[j + 1];
                        playerNames[j + 1] = tempName;
                    }
                }
            }

            Console.WriteLine();
            Console.WriteLine("--- ТОП-5 ИГРОКОВ ---");
            int limit = playerCount < 5 ? playerCount : 5;
            if (limit == 0)
            {
                Console.WriteLine("Список лидеров пока пуст.");
            }
            else
            {
                for (int i = 0; i < limit; i++)
                {
                    Console.WriteLine($"{i + 1}. {playerNames[i]} — {playerScores[i]} попыток");
                }
            }
            break;

        case "0":
            isRunning = false;
            break;

        default:
            Console.WriteLine("Неверный пункт меню.");
            break;
    }
}

void CheckPassword(string pass)
{
    bool hasLength = pass.Length >= 8;
    bool hasDigit = false;
    bool hasUpper = false;

    foreach (char c in pass)
    {
        if (char.IsDigit(c)) hasDigit = true;
        if (char.IsUpper(c)) hasUpper = true;
    }

    if (hasLength && hasDigit && hasUpper)
    {
        Console.WriteLine("Пароль надёжный");
    }
    else
    {
        List<string> errors = new List<string>();
        if (!hasLength) errors.Add("слишком короткий");
        if (!hasDigit) errors.Add("не содержит цифр");
        if (!hasUpper) errors.Add("не содержит заглавных букв");

        Console.WriteLine($"Ваш пароль {string.Join(" и ", errors)}.");
    }
}

int SumDigits(int n)
{
    if (n == 0) return 0;
    return n % 10 + SumDigits(n / 10);
}

double AverageTemp(double[] temps)
{
    double sum = 0;
    foreach (double t in temps)
    {
        sum += t;
    }
    return temps.Length > 0 ? sum / temps.Length : 0;
}

double MaxTemp(double[] temps)
{
    double max = temps[0];
    foreach (double t in temps)
    {
        if (t > max) max = t;
    }
    return max;
}

int CountAboveAverage(double[] temps)
{
    double avg = AverageTemp(temps);
    int count = 0;
    foreach (double t in temps)
    {
        if (t > avg) count++;
    }
    return count;
}
