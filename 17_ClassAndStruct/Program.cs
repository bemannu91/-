using System;

class ClassPoint
{
    public int X;
}

struct StructPoint
{
    public int X;
}

class Program
{
    static void Main()
    {
        ClassPoint a = new ClassPoint();
        a.X = 10;
        ClassPoint b = a;
        b.X = 20;
        Console.WriteLine($"Класс: a.X = {a.X}, b.X = {b.X}");

        StructPoint c = new StructPoint();
        c.X = 10;
        StructPoint d = c;
        d.X = 20;
        Console.WriteLine($"Структура: c.X = {c.X}, d.X = {d.X}");

        Console.ReadKey();
    }
}
