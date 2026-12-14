using System;
using System.Collections.Generic;

class Student
{
    public string Name { get; set; }
    public int Grade { get; set; }

    public Student(string name, int grade)
    {
        Name = name;
        Grade = grade;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"{Name}: {Grade}");
    }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>();
        students.Add(new Student("Иван", 4));
        students.Add(new Student("Анна", 5));
        students.Add(new Student("Олег", 3));

        int sum = 0;
        foreach (Student student in students)
        {
            student.ShowInfo();
            sum += student.Grade;
        }

        double average = (double)sum / students.Count;
        Console.WriteLine($"Средняя оценка: {average:F2}");

        Console.ReadKey();
    }
}
