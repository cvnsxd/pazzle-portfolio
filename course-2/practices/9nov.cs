var b1 = new Book();
var b2 = new Book("1984");
var b3 = new Book("Гарри Поттер", "Дж. Роулинг", 500);

b1.PrintInfo();
b2.PrintInfo();
b3.PrintInfo();

var c1 = new Car();
var c2 = new Car("Toyota");
var c3 = new Car("BMW", "M5");

c1.PrintInfo();
c2.PrintInfo();
c3.PrintInfo();

var p1 = new Player("Alex", 5);
var p2 = new Player("Alex", 5);
var p3 = p1;

p1.PrintInfo();
Console.WriteLine(p1 == p2);
Console.WriteLine(p1 == p3);
Console.WriteLine(p1.Equals(p2));

var user = new User { Login = "admin" };
user.Password = "12345";
Console.WriteLine(user.CheckPassword("12345"));
user.Password = "";

var point1 = new Point(2, 3);
var point2 = point1;

point2.Move(5, 5);
point1.Print();

class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Pages { get; set; }

    public Book()
    {
        Title = "Неизвестно";
        Author = "Неизвестен";
        Pages = 0;
    }

    public Book(string title)
    {
        Title = title;
        Author = "Неизвестен";
        Pages = 0;
    }

    public Book(string title, string author)
    {
        Title = title;
        Author = author;
        Pages = 0;
    }

    public Book(string title, string author, int pages)
    {
        Title = title;
        Author = author;
        Pages = pages;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Книга: {Title}, Автор: {Author}, Страниц: {Pages}");
    }
}

class Car
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Speed { get; set; }

    public Car() : this("Неизвестно", "Базовая", 0)
    {
    }

    public Car(string brand) : this(brand, "Базовая", 60)
    {
    }

    public Car(string brand, string model) : this(brand, model, 120)
    {
    }

    public Car(string brand, string model, int speed)
    {
        Brand = brand;
        Model = model;
        Speed = speed;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Авто: {Brand} {Model}, Скорость: {Speed} км/ч");
    }
}

class Player
{
    public string Name;
    public int Level;

    public Player(string name, int level)
    {
        Name = name;
        Level = level;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Игрок: {Name}, Уровень: {Level}");
    }

    public override bool Equals(object? obj)
    {
        if (obj is Player other)
        {
            return Name == other.Name && Level == other.Level;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Name, Level);
    }
}

class User
{
    public string Login { get; set; } = string.Empty;
    private string password = string.Empty;

    public string Password
    {
        get => password;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Ошибка: пароль не может быть пустым");
            }
            else
            {
                password = value;
                Console.WriteLine("Пароль обновлен");
            }
        }
    }

    public bool CheckPassword(string input)
    {
        return password == input;
    }
}

class Point
{
    public int X { get; set; }
    public int Y { get; set; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void Move(int dx, int dy)
    {
        X += dx;
        Y += dy;
    }

    public void Print()
    {
        Console.WriteLine($"({X}, {Y})");
    }
}
