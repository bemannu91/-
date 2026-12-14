using System;


class Program
{
    static void Main()
    {
        string name = "Андрей";
        int age = 26;
        int score = 10;
        Console.WriteLine($"Имя: {name}, возраст: {age}");
        Console.WriteLine($"Баллы до изменения: {score}");
        score = score + 5;
        Console.WriteLine($"Баллы после изменения: {score}");
        Console.ReadKey();
    }
}
