using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(Add(5, 3));
        Console.WriteLine(Add(5, 3, 2));
        Console.WriteLine(IsEven(6));
        SayHello("Иван");

        Console.ReadKey();
    }

    static int Add(int a, int b)
    {
        return a + b;
    }

    static int Add(int a, int b, int c)
    {
        return a + b + c;
    }

    static bool IsEven(int number)
    {
        return number % 2 == 0;
    }

    static void SayHello(string name)
    {
        Console.WriteLine($"Привет, {name}!");
    }
}
