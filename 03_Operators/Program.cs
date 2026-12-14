using System;

class Program
{
    static void Main()
    {
        int a = 10;
        int b = 3;
        Console.WriteLine(a + b);
        Console.WriteLine(a - b);
        Console.WriteLine(a * b);
        Console.WriteLine(a / b); // Целочисленное деление
        Console.WriteLine(a % b);
        Console.WriteLine((double)a / b);
        Console.WriteLine(a > b);
        Console.WriteLine(a > 0 && b > 0);
        Console.WriteLine(a == 10 || b == 10);
        Console.WriteLine(!(a == b));

        Console.ReadKey();
    }
}
