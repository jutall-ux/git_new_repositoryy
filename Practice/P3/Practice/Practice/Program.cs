var cat = new Cat("Кошара");
cat.Speak();
cat.Move();
cat.Eat();

class Animal
{
    public string Name;

    public Animal(string name)
    {
        Name = name;
    }

    public virtual void Move()
    {
        Console.WriteLine("Животное двигается");
    }

    public virtual void Speak()
    {
        Console.WriteLine("Животное издаёт звук");
    }
}

class Dog : Animal
{
    public Dog(string name) : base(name) { }

    public override void Speak()
        => Console.WriteLine("Собака говорит Гав-Гав");

    public override void Move()
    {
        base.Move();
        Console.WriteLine("Собака бежит по дороге");
    }

    public void Eat()
        => Console.WriteLine("Собака ест");
}

class Cat : Animal
{
    public Cat(string name) : base(name) { }

    public override void Speak()
        => Console.WriteLine("Кошка говорит Мяу Мяу");

    public void Eat()
        => Console.WriteLine("Кошка ест");
}