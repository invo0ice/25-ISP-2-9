Console.Write("Введите кол-во часов: ");
double h = double.Parse(Console.ReadLine()!);
Console.Write("Введите кол-во минут: ");
double m = double.Parse(Console.ReadLine()!);
Time time = new Time(h, m);
time.Print();

Console.WriteLine("Введите время выполнения одной операции в минутах: ");
double t = double.Parse(Console.ReadLine()!);
TTime time1 = new TTime(h, m, t);
time1.PrintTask();
class Time
{
    private double hours;
    public double Hours
    {
        get { return hours; }
        set { hours = value; }
    }
    private double minutes;
    public double Minutes
    {
        get { return minutes; }
        set { minutes = value; }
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
class TTime:Time 
{
    private double task;
    public double Task
    {
        get { return task; }
        set { task = value; }
    }
    public TTime(double _h, double _m, double _t) : base(_h, _m)
    {
        Task = _t;
    }
    private double TaskAmount()
    {
        return (Hours * 60 + Minutes) / Task;
    }
    public void PrintTask()
    {
        Console.WriteLine($"Количество операций которое можно выполнить за указанное время: {TaskAmount()}");
    }
}

