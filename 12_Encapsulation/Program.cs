using System;

class BankAccount
{
    private decimal balance;
    public string Owner { get; set; } = "";

    public decimal Balance
    {
        get { return balance; }
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0)
            balance += amount;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > balance)
            return false;

        balance -= amount;
        return true;
    }
}

class Program
{
    static void Main()
    {
        BankAccount account = new BankAccount();
        account.Owner = "Иван";
        account.Deposit(1000);
        Console.WriteLine(account.Withdraw(300));
        Console.WriteLine(account.Withdraw(2000));
        Console.WriteLine($"{account.Owner}: {account.Balance}");

        Console.ReadKey();
    }
}
