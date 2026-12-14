using System;

class Animal
{
    public virtual void MakeSound()
    {
        Console.WriteLine("Звук животного");
    }
}

class Dog : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Гав");
    }
}

class Cat : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Мяу");
    }
}

class Program
{
    static void Main()
    {
        Animal[] animals = { new Dog(), new Cat(), new Animal() };
        foreach (Animal animal in animals)
        {
            animal.MakeSound();
        }

        Console.ReadKey();
    }
}
