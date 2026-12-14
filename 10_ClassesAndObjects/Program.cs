using System;

class Student
{
    public string Name = "";
    public int Age;

    public void ShowInfo()
    {
        Console.WriteLine($"{Name}, {Age} лет");
    }
}

class Program
{
    static void Main()
    {
        Student first = new Student();
        first.Name = "Иван";
        first.Age = 20;
        first.ShowInfo();

        Student second = new Student();
        second.Name = "Анна";
        second.Age = 19;
        second.ShowInfo();

        Console.ReadKey();
    }
}
