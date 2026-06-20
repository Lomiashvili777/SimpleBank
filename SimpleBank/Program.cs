using System;

namespace _8H
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your name: ");
            string name1 = Console.ReadLine();

            Console.WriteLine("enter your pin: ");
            string pin1 = Console.ReadLine();

            BankAccount account1 = new BankAccount(name1, pin1);

            Console.WriteLine("\nCreate Seconmd account");

            Console.WriteLine("Enter name: ");
            string name2 = Console.ReadLine();

            Console.WriteLine("ENter pin: ");
            string pin2 = Console.ReadLine();

            BankAccount account2 = new BankAccount(name2, pin2);

            if (!account1.Login())
                return;

            while (true)
            {
                int choice = account1.ShowMenu();

                switch (choice)
                {
                    case 1:
                        account1.CheckBalance();
                        break;

                    case 2:
                        account1.Deposit();
                        break;

                    case 3:
                        account1.Withdraw();
                        break;

                    case 4:
                        Console.WriteLine("Goodbye!");
                        return;

                    case 5:
                        account1.ShowTransactions();
                        break;
                    case 6:
                        Console.Write("Enter amount to transfer: ");
                        decimal amount = Decimal.Parse(Console.ReadLine());

                        account1.Transfer(account2, amount);
                        break;
                    case 7:
                        Console.WriteLine("Account1 balance:");
                        account1.CheckBalance();
                        Console.WriteLine("Account2 balance:");
                        account2.CheckBalance();
                        break;

                    default:
                        Console.WriteLine("Invalid option");
                        break;
                }
            }
        }
    }
}
