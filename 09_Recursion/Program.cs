using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите число от 0 до 20: ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n < 0 || n > 20)
        {
            Console.WriteLine("Некорректное число");
            return;
        }

        Console.WriteLine($"{n}! = {Factorial(n)}");
        Console.WriteLine($"Сумма чисел от 1 до {n}: {Sum(n)}");

        Console.ReadKey();
    }

    static long Factorial(int n)
    {
        // Условие выхода из рекурсии
        if (n <= 1)
            return 1;

        return n * Factorial(n - 1);
    }

    static int Sum(int n)
    {
        if (n == 0)
            return 0;

        return n + Sum(n - 1);
    }
}
