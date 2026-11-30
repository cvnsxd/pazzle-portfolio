var dog1 = new Dog();
dog1.Name = "Шарик";
dog1.Eat();
dog1.Bark();

var cat1 = new Cat();
cat1.Name = "Мурка";
cat1.Eat();
cat1.Meow();

var dog2 = new Dog();
var cat2 = new Cat();
dog2.Speak();
cat2.Speak();

var dog3 = new Dog();
dog3.Move();

var cat4 = new Cat("Мурка");

var transport = new Transport();
var car = new Car();
var tesla = new ElectricCar();

transport.Drive();
car.Drive();
tesla.Drive();

class Animal
{
    public string Name { get; set; } = string.Empty;

    public Animal()
    {
    }

    public Animal(string name)
    {
        Name = name;
        Console.WriteLine($"Создано животное: {Name}");
    }

    public void Eat()
    {
        Console.WriteLine($"{Name} ест.");
    }

    public virtual void Speak()
    {
        Console.WriteLine("Животное издаёт звук");
    }

    public virtual void Move()
    {
        Console.WriteLine("Животное двигается.");
    }
}

class Dog : Animal
{
    public void Bark()
    {
        Console.WriteLine("Собака лает.");
    }

    public override void Speak()
    {
        Console.WriteLine("Собака говорит: Гав-гав!");
    }

    public override void Move()
    {
        base.Move();
        Console.WriteLine("Собака бежит по дороге.");
    }
}

class Cat : Animal
{
    public Cat()
    {
    }

    public Cat(string name) : base(name)
    {
        Console.WriteLine($"Создана кошка по имени {Name}");
    }

    public void Meow()
    {
        Console.WriteLine("Кошка мяукает.");
    }

    public override void Speak()
    {
        Console.WriteLine("Кошка говорит: Мяу!");
    }
}

class Transport
{
    public virtual void Drive()
    {
        Console.WriteLine("Транспорт движется");
    }
}

class Car : Transport
{
    public override void Drive()
    {
        Console.WriteLine("Машина едет по дороге");
    }
}

class ElectricCar : Car
{
    public override void Drive()
    {
        Console.WriteLine("Электромобиль тихо едет на батарее");
    }
}
