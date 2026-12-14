using System;

class Book
{
    public string Title;
    public int Pages;

    public Book() : this("Без названия", 0)
    {
    }

    public Book(string title, int pages)
    {
        this.Title = title;
        this.Pages = pages;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"{Title}, страниц: {Pages}");
    }
}

class Program
{
    static void Main()
    {
        Book book1 = new Book();
        Book book2 = new Book("Изучаем C#", 250);
        book1.ShowInfo();
        book2.ShowInfo();

        Console.ReadKey();
    }
}
