Worker[] workers = { new Manager { Name = "Анна" }, new Developer { Name = "Иван" } };
foreach (var w in workers)
{
    w.ShowInfo();
    w.Work();
}
var sup = new Soup();
sup.Cook();
var steik = new Steak();
steik.Cook();

abstract class Worker
{
    public string Name { get; set; }

    public abstract void Work();

    public void ShowInfo()
    {
        Console.WriteLine($"Работник {Name}");
    }
}

class Manager : Worker
{
    public override void Work()
    {
        Console.WriteLine("Планирует задачи");
    }
}

class Developer : Worker
{
    public override void Work()
    {
        Console.WriteLine("Пишет код");
    }
}

abstract class CookingProcess
{
    public abstract void Cook();
}

class Soup : CookingProcess
{
    public override void Cook()
    {
        Console.WriteLine("Суп варится");
    }
}

class Steak : CookingProcess
{
    public override void Cook()
    {
        Console.WriteLine("Стейк жарится");
    }
}