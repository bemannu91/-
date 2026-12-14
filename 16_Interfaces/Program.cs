using System;

interface IPrintable
{
    void Print();
}

class Report : IPrintable
{
    public void Print()
    {
        Console.WriteLine("Печать отчёта");
    }
}

class Receipt : IPrintable
{
    public void Print()
    {
        Console.WriteLine("Печать чека");
    }
}

class Program
{
    static void Main()
    {
        IPrintable report = new Report();
        IPrintable receipt = new Receipt();
        report.Print();
        receipt.Print();

        Console.ReadKey();
    }
}
