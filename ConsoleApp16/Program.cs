using System;

class Program
{
    static void Main()
    {
        // Задание 1
        Device kettle = new Kettle("Чайник", "Кипятит воду");
        kettle.Show();
        kettle.Desc();
        kettle.Sound();

        Device microwave = new Microwave("Микроволновка", "Разогревает еду");
        microwave.Show();
        microwave.Desc();
        microwave.Sound();

        Device car = new Car("Автомобиль", "Перевозит людей");
        car.Show();
        car.Desc();
        car.Sound();

        Device ship = new Ship("Пароход", "Плавает по воде");
        ship.Show();
        ship.Desc();
        ship.Sound();


        // Задание 2
        Instrument violin = new Violin("Скрипка", "Струнный инструмент", "История скрипки...");
        violin.Show();
        violin.Desc();
        violin.Sound();
        violin.History();

        Instrument trombone = new Trombone("Тромбон", "Духовой инструмент", "История тромбона...");
        trombone.Show();
        trombone.Desc();
        trombone.Sound();
        trombone.History();

        Instrument ukulele = new Ukulele("Укулеле", "Щипковый инструмент", "История укулеле...");
        ukulele.Show();
        ukulele.Desc();
        ukulele.Sound();
        ukulele.History();

        Instrument cello = new Cello("Виолончель", "Смычковый инструмент", "История виолончели...");
        cello.Show();
        cello.Desc();
        cello.Sound();
        cello.History();


        // Задание 3
        Worker[] workers =
        {
            new President(),
            new Security(),
            new Manager(),
            new Engineer()
        };

        foreach (Worker w in workers)
            w.Print();
    }
}

// Задание 1
class Device
{
    protected string name;
    protected string desc;

    public Device(string name, string desc)
    {
        this.name = name;
        this.desc = desc;
    }

    public virtual void Sound()
    {
        Console.WriteLine("Устройство издает звук");
    }

    public void Show()
    {
        Console.WriteLine("Название: " + name);
    }

    public void Desc()
    {
        Console.WriteLine("Описание: " + desc);
    }
}

class Kettle : Device
{
    public Kettle(string n, string d) : base(n, d) { }

    public override void Sound()
    {
        Console.WriteLine("Чайник: свистит");
    }
}

class Microwave : Device
{
    public Microwave(string n, string d) : base(n, d) { }

    public override void Sound()
    {
        Console.WriteLine("Микроволновка: пищит");
    }
}

class Car : Device
{
    public Car(string n, string d) : base(n, d) { }

    public override void Sound()
    {
        Console.WriteLine("Автомобиль: бип-бип");
    }
}

class Ship : Device
{
    public Ship(string n, string d) : base(n, d) { }

    public override void Sound()
    {
        Console.WriteLine("Пароход: ту-тууу");
    }
}

// Задание 2
class Instrument
{
    protected string name;
    protected string desc;
    protected string history;

    public Instrument(string name, string desc, string history)
    {
        this.name = name;
        this.desc = desc;
        this.history = history;
    }

    public virtual void Sound()
    {
        Console.WriteLine("Инструмент звучит");
    }

    public void Show()
    {
        Console.WriteLine("Название: " + name);
    }

    public void Desc()
    {
        Console.WriteLine("Описание: " + desc);
    }

    public void History()
    {
        Console.WriteLine(history);
    }
}

class Violin : Instrument
{
    public Violin(string n, string d, string h) : base(n, d, h) { }

    public override void Sound()
    {
        Console.WriteLine("Скрипка: виу-виу");
    }
}

class Trombone : Instrument
{
    public Trombone(string n, string d, string h) : base(n, d, h) { }

    public override void Sound()
    {
        Console.WriteLine("Тромбон: брууум");
    }
}

class Ukulele : Instrument
{
    public Ukulele(string n, string d, string h) : base(n, d, h) { }

    public override void Sound()
    {
        Console.WriteLine("Укулеле: тинь-тинь");
    }
}

class Cello : Instrument
{
    public Cello(string n, string d, string h) : base(n, d, h) { }

    public override void Sound()
    {
        Console.WriteLine("Виолончель: уууум");
    }
}

//  Задание 3 
abstract class Worker
{
    public abstract void Print();
}

class President : Worker
{
    public override void Print()
    {
        Console.WriteLine("Президент компании");
    }
}

class Security : Worker
{
    public override void Print()
    {
        Console.WriteLine("Охранник");
    }
}

class Manager : Worker
{
    public override void Print()
    {
        Console.WriteLine("Менеджер");
    }
}

class Engineer : Worker
{
    public override void Print()
    {
        Console.WriteLine("Инженер");
    }
}