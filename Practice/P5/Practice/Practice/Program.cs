var Animal = [Dog("Рекс"), Cat("Мурка")];
var c = new Circle(2);
Transpo
c.Print();
var v = new Rectangle(2,3);
v.Print();
foreach i in Animal{
    var b = new Dog('k');
    b.MakeSound();
    var g = new Cat(2);
    g.MakeSound();
}

abstract class Shape
{
    public abstract string Name { get; }
    public abstract double GetArea();

    public void Print()
        => Console.WriteLine($"{Name}: площадь = {GetArea()}");
}

class Circle : Shape
{
    public double Radius;

    public override string Name => "Круг";
    public override double GetArea() => Math.PI * Radius * Radius;
}
class Rectangle : Shape
{
    public double Width;
    public double Height;


    public override string Name => "Треугольник";
    public override double GetArea() => Width * Height;
}
abstract class Animal(string name)
{
    public string Name = name;
    Console.WriteLine($"Создано животное: {name}");
    public Eat()
    {
        Console.WriteLine($"{Name} - ест");
    }
    abstract MakeSound();
}
class Dog : Animal
{
    override abstract MakeSound()
    {
        Console.WriteLine($"{name}: Гав-Гав");
    }
}
class Cat : Animal
{
    override abstract MakeSound()
    {
        Console.WriteLine($"{name}: Мяу!");
    }
}
abstract class Transport
{
    public void Move()
    {
        Start();
        MoveCore();
        Stop();
    }
    protected void Start()
    {
        Console.WriteLine("Старт");
    }
    protected void Stop()
    {
        Console.WriteLine("Стоп");
    }
    protected abstract void MoveCore();
}
class Car : Transport
{
    protected override void MoveCore()
    {
        Console.WriteLine("Машина едет по дороге");
    }
}
class Boat : Transport
{
    protected override void MoveCore()
    {
        Console.WriteLine("Лодка плывёт по воде");
    }
}