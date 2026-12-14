using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 4, 7, 2, 9, 1 };
        int sum = 0;
        int max = numbers[0];

        for (int i = 0; i < numbers.Length; i++)
        {
            sum += numbers[i];
            if (numbers[i] > max)
                max = numbers[i];
        }

        Console.WriteLine($"Первый элемент: {numbers[0]}");
        Console.WriteLine($"Сумма: {sum}");
        Console.WriteLine($"Среднее: {(double)sum / numbers.Length}");
        Console.WriteLine($"Максимум: {max}");

        Console.ReadKey();
    }
}
