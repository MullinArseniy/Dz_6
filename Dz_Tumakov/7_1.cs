using Dz_Tumakov_BankType;

namespace Ex_7_1
{
    public class BankAccount
    {
        private int accountNumber;
        private decimal balance;
        private BankType accountType;


        public BankAccount(decimal balance, BankType type, int number)
        {
            accountNumber = number;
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

     public class Ex_71
    {
         public static void Ex_7_1()
        {
            Console.WriteLine("\tЗадание 1\n");
            BankAccount account = new BankAccount(15000, BankType.Savings, 1);
            account.PrintInfo();
        }
    }
}
