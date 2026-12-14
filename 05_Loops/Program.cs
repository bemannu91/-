using System;

class Program
{
    static void Main()
    {
        int sum = 0;
        for (int i = 1; i <= 5; i++)
        {
            sum += i;
        }
        Console.WriteLine($"Сумма от 1 до 5: {sum}");

        int n = 3;
        while (n > 0)
        {
            Console.WriteLine(n);
            n--;
        }

        int k = 1;
        do
        {
            Console.WriteLine(k);
            k++;
        } while (k <= 3);

        string[] names = { "Анна", "Иван", "Олег" };
        foreach (string name in names)
            Console.WriteLine(name);

        Console.ReadKey();
    }
}
