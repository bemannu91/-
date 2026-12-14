using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> names = new List<string>();
        names.Add("Иван");
        names.Add("Анна");
        names.Add("Олег");
        names.Remove("Олег");

        foreach (string name in names)
            Console.WriteLine(name);

        Dictionary<string, int> grades = new Dictionary<string, int>();
        grades.Add("Иван", 4);
        grades.Add("Анна", 5);
        foreach (KeyValuePair<string, int> item in grades)
            Console.WriteLine($"{item.Key}: {item.Value}");

        Console.ReadKey();
    }
}
