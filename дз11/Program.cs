using System;
using System.Diagnostics;

namespace дз11
{
    public class BankAccount
    {
        private string _accountNumber;
        private string _accountType;
        private string _holder;

        public string AccountNumber { get { return _accountNumber; } }
        public string AccountType { get { return _accountType; } }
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

        [Conditional("DEBUG_ACCOUNT")]
        public void DumpToScreen()
        {
            Console.WriteLine("=== Детали банковского счёта ===");
            Console.WriteLine("Номер счёта: " + _accountNumber);
            Console.WriteLine("Тип счёта:   " + _accountType);
            Console.WriteLine("Держатель:   " + _holder);
            Console.WriteLine("================================");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount("123456", "Депозит", "Иванов И.И.");

            Console.WriteLine("Обычный вывод:");
            Console.WriteLine(account.AccountNumber);

            account.DumpToScreen();

            Console.ReadKey();
        }
    }
}