Shape[] shapes =
{
    new Circle { Radius = 5 },
    new Rectangle { Width = 4, Height = 6 }
};

foreach (var s in shapes)
{
    s.Print();
}

Animal[] animals =
{
    new Dog("Рекс"),
    new Cat("Мурка")
};

foreach (var a in animals)
{
    a.Eat();
    a.MakeSound();
}

IPlayable[] instruments =
{
    new Guitar(),
    new Piano(),
    new Drum()
};

foreach (var i in instruments)
{
    i.Play();
}

TextDocument doc = new TextDocument();
doc.Read("data.txt");
doc.Write("data.txt", "Привет, мир!");
doc.Save();

public abstract class Shape
{
    public abstract string Name { get; }
    public abstract double GetArea();

    public void Print()
    {
        Console.WriteLine($"{Name}: площадь = {GetArea()}");
    }
}

public class Circle : Shape
{
    public double Radius { get; set; }
    public override string Name => "Круг";

    public override double GetArea()
    {
        return Math.PI * Radius * Radius;
    }
}

public class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }
    public override string Name => "Прямоугольник";

    public override double GetArea()
    {
        return Width * Height;
    }
}

public abstract class Animal
{
    public string Name { get; set; }

    public Animal(string name)
    {
        Name = name;
        Console.WriteLine($"Создано животное: {Name}");
    }

    public void Eat()
    {
        Console.WriteLine($"{Name} ест.");
    }

    public abstract void MakeSound();
}

public class Dog : Animal
{
    public Dog(string name) : base(name)
    {
    }

    public override void MakeSound()
    {
        Console.WriteLine($"{Name}: Гав-гав!");
    }
}

public class Cat : Animal
{
    public Cat(string name) : base(name)
    {
    }

    public override void MakeSound()
    {
        Console.WriteLine($"{Name}: Мяу!");
    }
}

public interface IPlayable
{
    void Play();
}

public class Guitar : IPlayable
{
    public void Play()
    {
        Console.WriteLine("Гитара играет аккорды");
    }
}

public class Piano : IPlayable
{
    public void Play()
    {
        Console.WriteLine("Пианино играет мелодию");
    }
}

public class Drum : IPlayable
{
    public void Play()
    {
        Console.WriteLine("Барабан отбивает ритм");
    }
}

public interface IReadable
{
    void Read(string filename);
}

public interface IWritable
{
    void Write(string filename, string content);
}

public interface ISavable
{
    void Save();
}

public class TextDocument : IReadable, IWritable, ISavable
{
    private string content = string.Empty;

    public void Read(string filename)
    {
        Console.WriteLine($"Чтение из файла {filename}");
        content = "Текст из файла";
    }

    public void Write(string filename, string content)
    {
        Console.WriteLine($"Запись в файл {filename}: {content}");
        this.content = content;
    }

    public void Save()
    {
        Console.WriteLine($"Файл сохранён. Содержимое: {content}");
    }
}
