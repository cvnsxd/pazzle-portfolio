var p = new Person();
p.Name = "Алиса";
p.Age = 25;
p.Age = -5;

var bankAccount = new BankAccount();
bankAccount.Deposit(1000);
bankAccount.Withdraw(400);
bankAccount.ShowBalance();
bankAccount.Withdraw(800);

var t = new Thermometer();
t.TemperatureCelsius = 25;
Console.WriteLine(t.TemperatureFahrenheit);

var dog = new Dog();
dog.Run();
dog.Eat();

var car = new Car { Model = "Audi" };
car.Accelerate(100);
car.ShowInfo();
car.Move();

var bike = new Bicycle { Model = "Cube" };
bike.Pedal();
bike.ShowInfo();
bike.Move();

var acc = new SavingsAccount("Анна", 5);
acc.Deposit(1000);
acc.AddInterest();
acc.ShowBalance();
acc.Withdraw(300);
acc.ShowBalance();

class Person
{
    private string name = string.Empty;
    private int age;

    public string Name
    {
        get => name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Ошибка: имя не может быть пустым");
            }
            else
            {
                name = value;
            }
        }
    }

    public int Age
    {
        get => age;
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Ошибка: возраст не может быть отрицательным");
            }
            else
            {
                age = value;
            }
        }
    }
}

class BankAccount
{
    private decimal balance;

    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            balance += amount;
        }
    }

    public void Withdraw(decimal amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
        }
        else
        {
            Console.WriteLine("Ошибка: недостаточно средств или некорректная сумма");
        }
    }

    public void ShowBalance()
    {
        Console.WriteLine($"Текущий баланс: {balance} руб.");
    }
}

class Thermometer
{
    private double temperatureCelsius;

    public double TemperatureCelsius
    {
        get => temperatureCelsius;
        set
        {
            if (value < -273)
            {
                Console.WriteLine("Ошибка: температура не может быть ниже -273");
            }
            else
            {
                temperatureCelsius = value;
            }
        }
    }

    public double TemperatureFahrenheit => (temperatureCelsius * 9 / 5) + 32;
}

class Animal
{
    protected int energy = 100;

    public void Eat()
    {
        energy += 10;
        Console.WriteLine($"Животное поело. Энергия: {energy}");
    }
}

class Dog : Animal
{
    public void Run()
    {
        energy -= 20;
        Console.WriteLine($"Собака побегала. Энергия: {energy}");
    }
}

class Transport
{
    public string Model { get; set; } = string.Empty;
    protected int Speed = 0;

    public void ShowInfo()
    {
        Console.WriteLine($"Модель: {Model}, скорость: {Speed} км/ч");
    }

    public virtual void Move()
    {
        Console.WriteLine("Транспорт движется");
    }
}

class Car : Transport
{
    public void Accelerate(int value)
    {
        if (Speed + value > 200)
        {
            Console.WriteLine("Слишком большая скорость!");
        }
        else
        {
            Speed += value;
        }
    }

    public override void Move()
    {
        Console.WriteLine("Машина едет по дороге");
    }
}

class Bicycle : Transport
{
    public void Pedal()
    {
        Speed += 5;
    }

    public override void Move()
    {
        Console.WriteLine("Велосипед крутит педали");
    }
}

class Account
{
    private decimal balance;

    public string Owner { get; set; }

    public decimal Balance => balance;

    public Account(string owner)
    {
        Owner = owner;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            balance += amount;
        }
    }

    public void Withdraw(decimal amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
        }
        else
        {
            Console.WriteLine("Ошибка: недостаточно средств");
        }
    }

    public void ShowBalance()
    {
        Console.WriteLine($"Баланс: {Balance} руб.");
    }
}

class SavingsAccount : Account
{
    private decimal interestRate;

    public SavingsAccount(string owner, decimal rate) : base(owner)
    {
        interestRate = rate;
    }

    public void AddInterest()
    {
        Deposit(Balance * (interestRate / 100));
    }
}
