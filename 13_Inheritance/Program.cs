using System;

class Person
{
    protected string name;

    public Person(string name)
    {
        this.name = name;
    }

    public void SayHello()
    {
        Console.WriteLine($"Привет, меня зовут {name}");
    }
}

class Student : Person
{
    public string Group;

    public Student(string name, string group) : base(name)
    {
        Group = group;
    }

    public void Study()
    {
        Console.WriteLine($"{name} учится в группе {Group}");
    }
}

class Program
{
    static void Main()
    {
        Student student = new Student("Андрей", "ИЗу-301");
        student.SayHello(); // Метод родительского класса
        student.Study();

        Console.ReadKey();
    }
}
