using System;

class Counter
{
    public static int Count = 0;

    public Counter()
    {
        Count++;
    }

    public static void ShowCount()
    {
        Console.WriteLine($"Создано объектов: {Count}");
    }
}

class Program
{
    static void Main()
    {
        Counter first = new Counter();
        Counter second = new Counter();
        Counter.ShowCount();

        Console.ReadKey();
    }
}
