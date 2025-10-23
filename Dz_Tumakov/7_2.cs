using Dz_Tumakov_BankType;
using Ex_7_1;

namespace Ex_7_2
{
    class BankAccount2
    {
        private int accountNumber;
        private decimal balance;
        private BankType accountType;
        private static int nextAccountNumber = 1000;

        private static int GenerateNextAccountNumber()
        {
            return nextAccountNumber++;
        }


        public BankAccount2(decimal balance, BankType type)
        {
            accountNumber = GenerateNextAccountNumber();
            this.balance = balance;
            accountType = type;
        }


        public int AccountNumber
        {
            get { return accountNumber; }
        }

        public decimal Balance
        {
            get { return balance; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Баланс не может являться отрицательным");
                }

                balance = value;
            }
        }

        public BankType Type
        {
            get { return accountType; }
            set { accountType = value; }
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Номер счета: {accountNumber}");
            Console.WriteLine($"Баланс: {balance} руб.");
            Console.WriteLine($"Тип счета: {accountType}\n");
        }
    }

    public class Ex_72
    {
        public static void Ex_7_2()
        {
            Console.WriteLine("\n\tЗадание 2\n");
            BankAccount2 account = new BankAccount2(5000, BankType.Current);
            account.PrintInfo();
            
            BankAccount2 account2 = new BankAccount2(20000, BankType.Savings);
            account2.PrintInfo();
        }
    }
}
