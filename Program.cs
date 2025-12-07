using System;

class Book
{
    public string Title;
    public string Author;
    public int Year;
    public bool IsAvailable;

    public Book()
    {
        Title = "Неизвестно";
        Author = "Неизвестен";
        Year = 0;
        IsAvailable = false;
    }

    public Book(string title, string author, int year, bool isAvailable)
    {
        this.Title = title;
        this.Author = author;
        this.Year = year;
        this.IsAvailable = isAvailable;
    }

    public void PrintInfo()
    {
        string availableText = IsAvailable ? "Да" : "Нет";
        Console.WriteLine($"Название: \"{Title}\", Автор: {Author}, Год: {Year}, Доступна: {availableText}");
    }
}

class BankAccount
{
    public string AccountNumber;
    private decimal Balance;

    public BankAccount(string accountNumber, decimal initialBalance = 0)
    {
        this.AccountNumber = accountNumber;
        this.Balance = initialBalance;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма пополнения должна быть положительной");
            return;
        }
        this.Balance += amount;
        Console.WriteLine($"Счёт пополнен на {amount}₽");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма снятия должна быть положительной");
            return;
        }

        if (amount > this.Balance)
        {
            Console.WriteLine("Недостаточно средств на счёте");
            return;
        }

        this.Balance -= amount;
        Console.WriteLine($"Со счёта снято {amount}₽");
    }

    public void PrintBalance()
    {
        Console.WriteLine($"Текущий баланс: {this.Balance}₽");
    }
}

class Car
{
    public string Model;
    public int Speed;
    public int MaxSpeed;

    public Car(string model, int maxSpeed)
    {
        this.Model = model;
        this.MaxSpeed = maxSpeed;
        this.Speed = 0;
    }

    public void Accelerate(int delta)
    {
        if (delta <= 0)
        {
            Console.WriteLine("Дельта скорости должна быть положительной");
            return;
        }

        this.Speed += delta;

        if (this.Speed > this.MaxSpeed)
        {
            this.Speed = this.MaxSpeed;
        }

        Console.WriteLine($"Скорость увеличена до {this.Speed} км/ч");
    }

    public void Brake()
    {
        this.Speed = 0;
        Console.WriteLine("Автомобиль остановлен");
    }

    public void PrintSpeed()
    {
        Console.WriteLine($"Модель: {Model}, Текущая скорость: {Speed} км/ч");
    }
}

class Dice
{
    private int _sides;
    private Random random;

    public Dice(int sides = 6)
    {
        this._sides = sides;
        this.random = new Random();
    }

    public int Roll()
    {
        return random.Next(1, _sides + 1);
    }
}

class Character
{
    public int Health;
    public int Mana;
    public string Name;

    public Character(string name, int health, int mana)
    {
        this.Name = name;
        this.Health = health;
        this.Mana = mana;
    }

    public void Attack()
    {
        Console.WriteLine($"{Name} атакует!");
    }

    public void PrintInfo()
    {
        Console.WriteLine($"{Name}: Здоровье = {Health}, Мана = {Mana}");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ЗАДАНИЕ 1: Книга ===");
        Book book1 = new Book();
        Book book2 = new Book("Война и мир", "Толстой", 1869, true);

        book1.PrintInfo();
        book2.PrintInfo();
        Console.WriteLine();

        Console.WriteLine("=== ЗАДАНИЕ 2: Банковский счёт ===");
        BankAccount account = new BankAccount("1234567890", 0);
        account.Deposit(1000);
        account.Withdraw(500);
        account.PrintBalance();
        Console.WriteLine();

        Console.WriteLine("=== ЗАДАНИЕ 3: Автомобиль ===");
        Car car = new Car("Tesla Model S", 250);
        car.PrintSpeed();
        car.Accelerate(120);
        car.PrintSpeed();
        car.Brake();
        car.PrintSpeed();
        Console.WriteLine();

        Console.WriteLine("=== ЗАДАНИЕ 4: Игральный кубик ===");
        Dice dice6 = new Dice();
        Dice dice12 = new Dice(12);

        Console.Write("6-гранный кубик: ");
        for (int i = 0; i < 3; i++)
        {
            Console.Write(dice6.Roll());
            if (i < 2) Console.Write(", ");
        }
        Console.WriteLine();

        Console.Write("12-гранный кубик: ");
        for (int i = 0; i < 3; i++)
        {
            Console.Write(dice12.Roll());
            if (i < 2) Console.Write(", ");
        }
        Console.WriteLine();
        Console.WriteLine();

        Console.WriteLine("=== ЗАДАНИЕ 5: Персонажи ===");
        Character warrior = new Character("Воин", 200, 50);
        Character mage = new Character("Маг", 100, 200);
        Character archer = new Character("Лучник", 150, 100);

        warrior.PrintInfo();
        mage.PrintInfo();
        archer.PrintInfo();
        Console.WriteLine();

        warrior.Attack();
        mage.Attack();
        archer.Attack();
    }
}