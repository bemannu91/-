using System;

class Program
{
    static void Main()
    {
        int count = 15;
        long population = 8000000000L;
        double temperature = 36.6;
        decimal price = 199.90m;
        char grade = 'A';
        string city = "Уфа";
        bool isStudent = true;

        Console.WriteLine($"{count}, {population}, {temperature}, {price}");
        Console.WriteLine($"{grade}, {city}, {isStudent}");

        int number = int.Parse("25");
        double result = number; // Неявное преобразование
        int whole = (int)temperature; // Явное преобразование
        Console.WriteLine($"{result}, {whole}");
        Console.ReadKey();
    }
}
