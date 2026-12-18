var balance1 = new BankAccount("Алексей",1_000_000);
var balance2 = new BankAccount("Елена", 3);
balance1.Deposit(500_000);
balance2.Withdraw(4);
balance1.PrintInfo();
balance2.PrintInfo();

var employee = new Employee("Елена", 30_000);
var manager = new Manager("Алексей", 30_000);
var developer = new Developer("Елена", 30_000);
employee.PrintInfo();
manager.PrintInfo();
developer.PrintInfo();

var product = new Product("Хлеб", 100, 10);
product.Price = -50;
Console.WriteLine($"Цена после попытки задать -50: {product.Price}");
product.Sell(3);
//product.Stock = 100; не скомпилируется т.к. Stock читает _stock а _stock приватная
if (!product.Sell(20))
{
    Console.WriteLine("Недостаточно товара");
}

var warrior = new Warrior("Поликарп", 30);
var mage = new Mage("Александр", 10);
var archer = new Archer("Николай", 20);
product.PrintInfo();
Character[] heroes = { warrior, mage, archer };
int rounds = 0;
var Boss = new Character("Архи-демон демонических клинков, демонической крови, разрушительной власти, подлого предательства и уничтожитель 200 миров: Андрей", 100);
while (Boss.Health > 0) {
    rounds++;
    foreach (var hero in heroes){
        Boss.Health = Boss.Health - hero.Attack();
        Console.WriteLine($"{hero.Name} атакует у босса осталось: {Boss.Health} здоровья");
        if(Boss.Health<=0) break;
    }
}
Console.WriteLine($"Босс побеждён за {rounds} раундов");

IOrderltem[] order =
{
    new Drink{Name="Кофе",Volume=200},
    new Drink{Name="Чай",Volume=300},
    new Food{Name="Сэндвич",Weight=250}
};
decimal ALL_price = 0;
foreach (var zakaz in order)
{
    zakaz.PrintInfo();
    ALL_price = ALL_price + zakaz.GetPrice();
    
}
Console.WriteLine($"Сумма заказа: {ALL_price}");
class BankAccount
{
    public string Owner;
    public decimal Balance;

    public BankAccount(string owner, decimal balance)
    {
        Owner = owner;
        Balance = balance;
    }
    public void Deposit(decimal sum)
    {
        Balance = Balance + sum;
    }
    public bool Withdraw(decimal sum)
    {
        if (Balance >= sum)
        {
            Console.WriteLine("Операция прошла успешно");
            Balance = Balance - sum;
            return true;
        }
        else
        {
            Console.WriteLine("Ошибка 1:Недостаточно средств");
            return false;
        }
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Владелец: {Owner}, Баланс: {Balance}");
    }
}
class Employee
{
    protected string Name;
    protected decimal BaseSalary;
    public Employee(string name, decimal baseSalary)
    {
        Name = name;
        BaseSalary = baseSalary;
    }

    public virtual decimal GetSalary()
    {
        return BaseSalary;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"{Name}, зарплата: {GetSalary()}");
    }
}
class Manager : Employee
{
    public Manager(string name, decimal baseSalary) : base(name, baseSalary) { }
    public override decimal GetSalary()
    {
        return BaseSalary * 1.5m;
    }
}
class Developer : Employee
{
    public Developer(string name, decimal baseSalary) : base(name, baseSalary) { }
    public override decimal GetSalary()
    {
        return BaseSalary * 1.2m;
    }
}           
class Product
{
    private decimal _price;     
    private int _stock;          

    public string Name { get; private set; }   

    public decimal Price
    {
        get => _price;
        set
        {
            if (value > 0)        
                _price = value;
        }
    }
    public int Stock => _stock;   

    public Product(string name, decimal price, int stock)
    {
        Name = name;
        Price = price;            
        _stock = stock;
    }

    public bool Sell(int count)
    {
        if (count <= 0) return false;   
        if (_stock >= count)            
        {
            _stock -= count;
            return true;
        }
        return false;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Товар: {Name}, Цена: {Price}, Остаток: {Stock}");
    }
}
class Character
{
    public string Name;
    public int Health;
    public Character(string name,int health)
    {
        Name = name;
        Health = health;
    }
    public virtual int Attack()
    {
        return 10;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Имя: {Name},здоровье :{Health}");
    }
}
class Warrior : Character
{
    public Warrior(string name, int health) : base(name, health) { }
    public override int Attack()
    {
        return 15;
    }
}
class Mage : Character
{
    public Mage(string name, int health) : base(name, health) { }
    public override int Attack()
    {
        return 20;
    }
}
class Archer : Character
{
    public Archer(string name, int health) : base(name, health) { }
    public override int Attack()
    {
        return 12;
    }
}
abstract class Menultem
{
    public string Name;
    public abstract decimal GetPrice();
}
interface IOrderltem
{
    decimal GetPrice();
    void PrintInfo();
}
class Drink : Menultem,IOrderltem
{
    public int Volume;
    public decimal Price;
    public override decimal GetPrice()
    {
        return Volume*0.05m;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Блюдо:{Name}, Цена: {GetPrice():F2}");
    }
}
class Food : Menultem, IOrderltem
{
    public int Weight;
    public decimal Price;
    public override decimal GetPrice()
    {
        return Weight * 0.02m;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Блюдо:{Name}, Цена: {GetPrice():F2}");
    }
}