using System;

class Program
{
    static void Main()
    {
        string text = "Hello C#";
        Console.WriteLine(text.Length);
        Console.WriteLine(text.ToUpper());
        Console.WriteLine(text.ToLower());
        Console.WriteLine(text.Contains("C#"));
        Console.WriteLine(text.Replace("Hello", "Привет"));
        string name = "Иван";
        Console.WriteLine($"Привет, {name}!");
        Console.ReadKey();


    }
}
