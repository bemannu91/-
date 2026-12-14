using System;

class Program
{
    static void Main()
    {
        int number = -5;
        if (number > 0)
            Console.WriteLine("Положительное число");
        else if (number < 0)
            Console.WriteLine("Отрицательное число");
        else
            Console.WriteLine("Ноль");

        int grade = 4;
        switch (grade)
        {
            case 5:
                Console.WriteLine("Отлично");
                break;
            case 4:
                Console.WriteLine("Хорошо");
                break;
            case 3:
                Console.WriteLine("Удовлетворительно");
                break;
            default:
                Console.WriteLine("Другая оценка");
                break;
        }
        Console.ReadKey();
    }
}
