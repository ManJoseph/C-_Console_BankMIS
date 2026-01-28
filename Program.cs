using BankingMIS;
using System.Diagnostics;

namespace BankingMIS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var bank  = new Bank();

            while (true)
            {
                Console.WriteLine("Welcome to Bank MIS");
                Console.WriteLine("1. Create Saving Account");
                Console.WriteLine("2. Create Current Account");
                Console.WriteLine("3. Deposit");
                Console.WriteLine("4. Withdraw");
                Console.WriteLine("5. Show Balance");
                Console.WriteLine("0. Exit");
                Console.WriteLine("Enter choice here: ");

                var choice = Console.ReadLine();
                try
                {
                    switch (choice)
                    {
                        case "1":
                            CreateSavingAccount(bank); break;
                        case "2":
                            CreateCurrentAccount(bank); break;
                        case "3":
                            DepositMoney(bank); break;
                        case "4":
                            WithdrawMoney(bank); break;
                        case "5":
                            ShowSummary(bank); break;
                        case "0":
                            return;
                    }
                }
                catch (Exception e) { 
                    Console.WriteLine($"Error: {e.Message}");
                }

            }
        }

        static void CreateSavingAccount(Bank bank)
        {
            Console.Write("Account Number: ");
            var accNo = Console.ReadLine();

            Console.Write("Owner: ");
            var owner = Console.ReadLine();

            Console.Write("Initial Balance: ");
            decimal.TryParse(Console.ReadLine(), out var initial);
            
            bank.CreateSavings(accNo, owner, initial);
            Console.WriteLine("Saving account created.");
        }

        static void CreateCurrentAccount(Bank bank)
        {
            Console.Write("Account Number: ");
            var accNo = Console.ReadLine();

            Console.Write("Owner: ");
            var owner = Console.ReadLine();

            Console.Write("Initial Balance: ");
            decimal.TryParse(Console.ReadLine(), out var initial);

            bank.CreateCurrent(accNo, owner, initial);
            Console.WriteLine("Current account created.");
        }

        static void ShowSummary(Bank bank)
        {
            Console.WriteLine("Enter Account: ");
            var acc = getOneAccount(bank);
            Console.WriteLine("Owner: " + acc.Owner);
            Console.WriteLine("Account: " + acc.AccountNumber);

            foreach(var account in acc.GetTransactions(5))
            {
                Console.WriteLine(account);
            }
        }

        static Account getOneAccount(Bank bank)
        {
            var accNo = Console.ReadLine() ?? "";
            return bank.GetAccount(accNo);
        }

        static void DepositMoney(Bank bank)
        {
            try
            {
                Console.Write("Enter Account Number: ");
                var acc = getOneAccount(bank);
                Console.Write("Enter the amount: ");
                if (decimal.TryParse(Console.ReadLine(), out var amount))
                {
                    if (amount <= 0)
                    {
                        Console.WriteLine("Amount must be positive.");
                        return;
                    }

                    acc.Deposit(amount);
                    Console.WriteLine($"Successfully deposited {amount:N2}. New balance: {acc.GetBalance():N2}");
                }
                else
                {
                    Console.WriteLine("Invalid amount entered!");
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }

        static void WithdrawMoney(Bank bank)
        {
            try
            {
                Console.Write("Enter Account Number: ");
                var acc = getOneAccount(bank);
                Console.Write("Enter the amount: ");
                if (decimal.TryParse(Console.ReadLine(), out var amount))
                {
                    if (amount <= 0)
                    {
                        Console.WriteLine("Amount must be positive.");
                        return;
                    }

                    acc.Withdraw(amount);
                    Console.WriteLine($"Successfully withdrew {amount:N2}. New balance: {acc.GetBalance():N2}");
                }
                else
                {
                    Console.WriteLine("Invalid amount entered!");
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }
}
