using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите целое число: ");
        try
        {
            int number = int.Parse(Console.ReadLine() ?? "");
            Console.WriteLine(100 / number);
        }
        catch (FormatException)
        {
            Console.WriteLine("Нужно ввести число");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Слишком большое или маленькое число");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("На ноль делить нельзя");
        }
        finally
        {
            Console.WriteLine("Конец программы");
        }

        Console.ReadKey();
    }
}
