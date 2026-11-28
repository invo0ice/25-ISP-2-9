Console.Write("Введите кол-во часов: ");
double h = double.Parse(Console.ReadLine()!);
Console.Write("Введите кол-во минут: ");
double m = double.Parse(Console.ReadLine()!);
Time time = new Time(h, m);
time.Print(); 
class Time
{
    private double hours;
    public double Hours
    { 
        private get { return hours; } 
        set { hours = value; } 
    }
    private double minutes;
    public double Minutes
    {
        private get { return minutes; }
        set {  minutes = value; }
    }
    public Time(double _h, double _m)
    {
        Hours = _h;
        Minutes = _m;
    }
    private double Result()
    {
        return (hours * 60) + minutes;
    }
    public void Print()
    {
        Console.WriteLine($"Общее кол-во минут {Result()}");
    }
}
