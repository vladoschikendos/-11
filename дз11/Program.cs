using System;

public class BankAccount
{
    private string _accountNumber;
    private string _accountType;
    private string _holder;

    public string AccountNumber
    {
        get { return _accountNumber; }
    }

    public string AccountType
    {
        get { return _accountType; }
    }

    public string Holder
    {
        get { return _holder; }
        set { _holder = value; }
    }

    public BankAccount(string accountNumber, string accountType, string holder)
    {
        _accountNumber = accountNumber;
        _accountType = accountType;
        _holder = holder;
    }
}

public class BankTransaction
{
    private readonly DateTime _date;
    private readonly decimal _amount;

    public DateTime Date
    {
        get { return _date; }
    }

    public decimal Amount
    {
        get { return _amount; }
    }

    public BankTransaction(decimal amount)
    {
        _date = DateTime.Now;
        _amount = amount;
    }
}

public class Program
{
    public static void Main()
    {
        BankAccount account = new BankAccount("123456", "Депозит", "Иванов И.И.");

        Console.WriteLine("Номер счёта: " + account.AccountNumber);
        Console.WriteLine("Тип счёта:   " + account.AccountType);
        Console.WriteLine("Держатель:   " + account.Holder);

        BankTransaction tx = new BankTransaction(1500m);

        Console.WriteLine("Дата операции:   " + tx.Date);
        Console.WriteLine("Сумма операции:  " + tx.Amount);

        account.Holder = "Петров П.П.";

        Console.WriteLine("Номер счёта: " + account.AccountNumber);
        Console.WriteLine("Тип счёта:   " + account.AccountType);
        Console.WriteLine("Держатель:   " + account.Holder);
    }
}