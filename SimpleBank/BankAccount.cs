using System;
using System.Collections.Generic;

namespace _8H
{
    class BankAccount
    {
        private string ownerName;
        private string pinCode;
        private decimal balance = 0;
        private List<string> transactions = new List<string>();
        private int attemptsLeft = 3;

        public BankAccount(string ownerName, string pinCode)
        {
            this.ownerName = ownerName;
            this.pinCode = pinCode;
            this.balance = 0;
        }

        private void AddMoney(decimal amount)
        {
            balance += amount;
        }

        private bool TakeMoney(decimal amount)
        {
            if (amount > balance)
                return false;

            balance -= amount;
            return true;
        }

        public bool Login()
        {
            while (attemptsLeft > 0)
            {
                Console.Write("Enter PIN: ");
                string input = Console.ReadLine();

                if (input == pinCode)
                {
                    Console.WriteLine($"Welcome {ownerName}! Login successful!");
                    return true;
                }

                attemptsLeft--;
                Console.WriteLine($"Wrong PIN. Attempts left: {attemptsLeft}");
            }

            Console.WriteLine("Account locked.");
            return false;
        }

        public int ShowMenu()
        {
            Console.WriteLine("\nWelcome to Simple Bank");
            Console.WriteLine("1. Check balance");
            Console.WriteLine("2. Deposit money");
            Console.WriteLine("3. Withdraw money");
            Console.WriteLine("4. Exit");
            Console.WriteLine("5. View Transactions");
            Console.WriteLine("6. Transfer money");
            Console.WriteLine("7. See both account balance");

            Console.Write("Choose option: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int choice))
                return choice;

            return -1;
        }

        public void CheckBalance()
        {
            Console.WriteLine($"Balance: {balance}");
        }

        public void Deposit()
        {
            Console.Write("Enter amount: ");
            string input = Console.ReadLine();

            if (!decimal.TryParse(input, out decimal amount) || amount <= 0)
            {
                Console.WriteLine("Invalid amount.");
                return;
            }

            balance += amount;
            transactions.Add($"Deposited +{amount}");
            Console.WriteLine($"Deposited {amount}. Balance: {balance}");
        }

        public void Withdraw()
        {
            Console.Write("Enter amount: ");
            string input = Console.ReadLine();

            if (!decimal.TryParse(input, out decimal amount) || amount <= 0)
            {
                Console.WriteLine("Invalid amount.");
                return;
            }

            if (amount > balance)
            {
                Console.WriteLine("Not enough balance.");
                return;
            }

            balance -= amount;
            transactions.Add($"Withdrew -{amount}");
            Console.WriteLine($"Withdraw successful. Balance: {balance}");
        }

        public void ShowTransactions()
        {
            Console.WriteLine("Transaction History:");

            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions yet.");
                return;
            }

            foreach (var t in transactions)
            {
                Console.WriteLine(t);
            }
        }

        public void ReceiveTransfer(decimal amount)
        {
            balance += amount;
            transactions.Add($"recived +{amount}");
        }


        public void Transfer(BankAccount targetAccount, decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("INvalid Amount.");
                return;
            }
            if (amount > balance)
            {
                Console.WriteLine("NOT enough Balance");
                return;
            }



          
            targetAccount.ReceiveTransfer(amount);

            transactions.Add($"Transfered -{-amount}");
            targetAccount.transactions.Add($"Received +{+amount}");

            Console.WriteLine($"Transferred {amount} successfully.");
        }
        
    }
}
