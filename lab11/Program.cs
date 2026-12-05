Console.Write("Введите диаметр: ");
int d = int.Parse(Console.ReadLine()!);
Console.Write("Введите материал: ");
string m = Console.ReadLine()!;
Console.Write("Введите цену: ");
decimal p = decimal.Parse(Console.ReadLine()!);
Tarelka tarelka = new Tarelka(d, m, p);
Console.WriteLine(tarelka);

Console.Write("Введите диаметр: ");
d = int.Parse(Console.ReadLine()!);
Console.Write("Введите материал: ");
m = Console.ReadLine()!;
Console.Write("Введите цену: ");
p = decimal.Parse(Console.ReadLine()!);
Console.WriteLine("Типы подвесок: Полярная, Троидальная, Азимутальная(по умолчанию)");
Console.Write("Введите подвеску: ");
string podv = Console.ReadLine()!;
SputnikovayaTarelka sputnikovayaTarelka = new SputnikovayaTarelka(d, m, p, podv);
Console.WriteLine(sputnikovayaTarelka);
class Tarelka
{
    private int diametr;
    public int Diametr
    {
        get { return diametr; }
        set
        {
            if (value>0) diametr = value;
        }
    }
    public string? Material {get;set;}
    private decimal price;
    public decimal Price
    {
        get {return price;}
        set
        {
            if (value>0) price = value;
        }
    }
    public Tarelka(int _diametr, string _material, decimal _price)
    {
        Diametr = _diametr;
        Material = _material;
        Price = _price;
    }
    protected virtual double Coast()
    {
        return (double)(Diametr / Price);
    }
    public override string? ToString()
    {
        return $"Диаметр тарелки: {Diametr}, материал: {Material}, " +
            $"цена: {Price}, качество {Coast()}";
    }
}
class SputnikovayaTarelka : Tarelka
{
    public string? Podveska {get;set;}
    public SputnikovayaTarelka(int _diametr, string _material, decimal _price, string _podveska) : base(_diametr, _material, _price)
    {
        Podveska = _podveska;
    }
    public override string ToString()
    {
        return $"Диаметр тарелки: {Diametr}, материал: {Material}, " +
            $"цена: {Price}, подвеска:{Podveska}, качество {Coast()}";
    }
    protected override double Coast()
    {
        if (Podveska == "Полярная") 
            return base.Coast() * 2;
        if (Podveska == "Троидальная")
            return base.Coast() * 2.5;
        return base.Coast();
    }
}
