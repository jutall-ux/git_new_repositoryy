var zooPark = new Zoo(5);
zooPark.Add(new Dog("Рекс"));
zooPark.Add(new Cat("Снежок"));
zooPark.Add(new Elephant("Балу"));

Console.WriteLine("=== Звуки ===");
zooPark.MakeAllSounds();

Console.WriteLine("=== Кормим ===");
zooPark.FeedAll();

public class Animal
{
    private int _energy = 100;
    public string Name { get; set; }

    public Animal() : this("Неизвестно") { }
    public Animal(string name) { Name = name; }

    public void Eat()
    {
        ChangeEnergy(+10);
        Console.WriteLine($"{Name} ест. Энергия: {_energy}");
    }

    public void Rest()
    {
        ChangeEnergy(+5);
        Console.WriteLine($"{Name} отдыхает. Энергия: {_energy}");
    }

    public virtual void MakeSound()
    {
        ChangeEnergy(-5);
        Console.WriteLine($"{Name} издаёт общий звук. Энергия: {_energy}");
    }

    protected void ChangeEnergy(int delta)
    {
        _energy += delta;
        if (_energy < 0) _energy = 0;
        if (_energy > 150) _energy = 150;
    }
}

public class Dog : Animal
{
    public Dog() : base("Собака") { }
    public Dog(string name) : base(name) { }

    public override void MakeSound()
    {
        ChangeEnergy(-5);
        Console.WriteLine($"{Name}: Гав-гав!");
    }

    public void Bark()
    {
        Console.WriteLine($"{Name} пытается лаять...");
        MakeSound();
    }
}

public class Cat : Animal
{
    public Cat() : base("Кошка") { }
    public Cat(string name) : base(name) { }

    public override void MakeSound()
    {
        ChangeEnergy(-5);
        Console.WriteLine($"{Name}: Мяу!");
    }

    public void Meow()
    {
        Console.WriteLine($"{Name} пытается мяукать...");
        MakeSound();
    }
}

public class Elephant : Animal
{
    public Elephant() : base("Слон") { }
    public Elephant(string name) : base(name) { }

    public override void MakeSound()
    {
        ChangeEnergy(-5);
        Console.WriteLine($"{Name}: Трууу!");
    }

    public void Trumpet()
    {
        Console.WriteLine($"{Name} трубит хоботом...");
        MakeSound();
    }
}
public class Zoo
{
    private Animal[] _animals;
    private int _count = 0;

    public Zoo(int capacity)
    {
        if (capacity <= 0) capacity = 1;
        _animals = new Animal[capacity];
    }

    public bool Add(Animal animal)
    {
        if (_count >= _animals.Length) return false; // нет места
        _animals[_count++] = animal;
        return true;
    }

    public void MakeAllSounds()
    {
        for (int i = 0; i < _count; i++)
            _animals[i].MakeSound();
    }

    public void FeedAll()
    {
        for (int i = 0; i < _count; i++)
            _animals[i].Eat();
    }
}

