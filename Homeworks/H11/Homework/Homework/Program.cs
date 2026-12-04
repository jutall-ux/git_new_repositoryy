var transport = new Transport { Model = "Lada" };
transport.ShowInfo();
transport.Move();
var bicycle = new Bicycle {};
bicycle.Pedal();
bicycle.Move();
var car = new Car {};
car.Accelerate(10);
car.Move();
var warrior = new Warrior {};
warrior.Attack();
var mage = new Mage {};
mage.Attack();
var archer = new Archer {};
archer.Attack();
class Transport
{
    public string Model { get; set; }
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
    public override void Move()
    {
        Console.WriteLine("Машина едет по дороге");
    }
    public void Accelerate(int value)
    {
        if (Speed + value > 200)
        {
            Console.WriteLine("Слишком большая скорость");
        }
        else
        {
            Speed = Speed + value;
        }
    }
}
class  Bicycle : Transport
{
    public override void Move()
    {
        Console.WriteLine("Велосипед крутит педали");
    }
    public void Pedal()
    {
        Speed = Speed + 5;
    }
}
abstract class Character
{
    string name { get; set; }
    public abstract void Attack(); 
}
class Warrior : Character
{
    public override void Attack()
    {
        Console.WriteLine("Воин атакует мечом!");
    }
}
class Mage : Character
{
    public override void Attack()
    {
        Console.WriteLine("Маг выпускает огненный шар!");
    }
}
class Archer : Character
{
    public override void Attack()
    {
        Console.WriteLine("Лучник стреляет из лука!");
    }
}