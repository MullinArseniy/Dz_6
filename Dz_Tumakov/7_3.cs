
using Dz_Tumakov_BankType;
using Ex_7_2;

namespace Ex_7_3
{
    internal class BankAccount3
    {
        private int accountNumber;
        private decimal balance;
        private BankType accountType;
        private static int nextAccountNumber = 1000;

        private static int GenerateNextAccountNumber()
        {
            return nextAccountNumber++;
        }


        public BankAccount3(decimal balance, BankType type)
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


        public void Deposit(decimal value)
        {
            if (value <= 0)
            {
                Console.WriteLine("Ошибка: Сумма пополнения должна быть положительной.");
                return;
            }

            balance += value;
            Console.WriteLine($"Операция прошла успешно \nБаланс: {balance}.");
        }

        public void Withdraw(decimal value)
        {
            if (value <= 0 || value> balance)
            {
                Console.WriteLine("Недостаточно средств");
                return;

            }

            balance -= value;
            Console.WriteLine($"Операция прошла успешно \nБаланс: {balance}.");
        }
        

        public void PrintInfo()
        {
            Console.WriteLine($"Номер счета: {accountNumber}");
            Console.WriteLine($"Баланс: {balance} руб.");
            Console.WriteLine($"Тип счета: {accountType} \n");
        }
    }

    public class Ex_73
    {
        public static void Ex_7_3()
        {
            Console.WriteLine("\n\tЗадание 3\n");
            BankAccount3 account = new BankAccount3(5000, BankType.Current);
            account.PrintInfo();

            account.Deposit(1000);

            account.Withdraw(4000);

            account.Withdraw(15000);

        }
    }
}
