
using System;

namespace bank_application
{
    public class Program
    {
        static void Main(string[] args)
        {
            //ShowWelcomeMessage();
            //ShowMenuDisplay();
            //ShowAccountDetailsDisplay();
            //ShowDepositLogic();
            //ShowWithdrawalLogic();
            


            string bankName = "Bank Of Ceylon (BOC)";
            Console.WriteLine(bankName);
                 
            Console.WriteLine("---------------------");
            Console.WriteLine("Welcome To Our Bank");
            Console.WriteLine("---------------------");

            Console.WriteLine("1) Account Number");
            Console.WriteLine("2) Name");
            Console.WriteLine("3) Date");

            Console.WriteLine("Enter the account holder name");
            string AccountHolderName = Console.ReadLine();
            Console.WriteLine("Account holder name: " + AccountHolderName);

            Console.WriteLine("Enter The Account Number");
            string AccountNumber = Console.ReadLine();
            Console.WriteLine("Account Number: " + AccountNumber);

            Console.WriteLine("Enter the balance");
            decimal Balance = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Current Balance: " + Balance);

            Console.WriteLine("Account holder name: " + AccountHolderName);
            Console.WriteLine("Account Number: " + AccountNumber);
            Console.WriteLine("Current Balance: " + Balance);

            Console.Clear();

            bool running = true;

            while (running)
            {
              

                Console.WriteLine("1) View Account");
                Console.WriteLine("2) Check Balance");
                Console.WriteLine("3) Deposit");
                Console.WriteLine("4) Withdraw");
                Console.WriteLine("5) Exit");

                Console.WriteLine("Choose a menu option");
                string choice = Console.ReadLine();

                

                switch (choice)
                {
                    case "1":

                        Console.WriteLine("Account Details");
                        Console.WriteLine("Account holder name: " + AccountHolderName);
                        Console.WriteLine("Account Number: " + AccountNumber);

                        Console.WriteLine("Press Any Key To Continue...");
                        Console.ReadKey();

                        break;

                    case "2":

                        Console.WriteLine("Your balance is: Rs " + Balance);

                        Console.WriteLine("\nPress Any Key To Continue...");
                        Console.ReadKey();

                        break;

                    case "3":
                        Console.Write("Enter the balance");
                        Console.WriteLine("Enter Amount To Deposit: Rs");

                        decimal depositAmount = decimal.Parse(Console.ReadLine());

                        if (depositAmount > 0)
                        {
                            Balance += depositAmount;

                            Console.WriteLine("Your deposit was successful");
                            Console.WriteLine("Updated Balance: Rs " + Balance);
                        }
                        else
                        {
                            Console.WriteLine("Invalid amount");
                        }

                        Console.WriteLine("\nPress Any Key To Continue...");
                        Console.ReadKey();

                        break;

                    case "4":

                        Console.WriteLine("Enter Amount To Withdraw: Rs");

                        decimal withdrawalAmount = decimal.Parse(Console.ReadLine());

                        if (withdrawalAmount > 0 && withdrawalAmount <= Balance)
                        {
                            Balance -= withdrawalAmount;

                            Console.WriteLine("Withdrawal successful");
                            Console.WriteLine("Remaining balance: Rs " + Balance);
                        }
                        else
                        {
                            Console.WriteLine("Invalid amount");
                        }

                        Console.WriteLine("\nPress Any Key To Continue...");
                        Console.ReadKey();

                        break;

                    case "5":

                        Console.WriteLine("Thank you for banking with us...");
                        running = false;

                        break;

                    default:

                        Console.WriteLine("Invalid choice, try again");

                        Console.WriteLine("\nPress Any Key To Continue...");
                        Console.ReadKey();

                        break;
                }
            }
        }

        static void ShowWelcomeMessage()
        {
            Console.WriteLine("--------------------------");
            Console.WriteLine("Welcome To Our Bank");
            Console.WriteLine("--------------------------");
        }

        static void ShowMenuDisplay()
        {
            Console.WriteLine("1) Account Number");
            Console.WriteLine("2) Name");
            Console.WriteLine("3) Date");
        }

        static void ShowAccountDetailsDisplay()
        {
            Console.WriteLine("Enter the account holder name");
            string AccountHolderName = Console.ReadLine();
            Console.WriteLine("Account holder name: " + AccountHolderName);

            Console.WriteLine("Enter The Account Number");
            string AccountNumber = Console.ReadLine();
            Console.WriteLine("Account Number: " + AccountNumber);

            Console.WriteLine("Enter the balance");
            decimal Balance = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Current Balance: " + Balance);

            Console.WriteLine("Account holder name: " + AccountHolderName);
            Console.WriteLine("Account Number: " + AccountNumber);
            Console.WriteLine("Current Balance: " + Balance);
        }

        static void ShowDepositLogic()
        {
            //Console.Write("Enter the balance");
            decimal Balance = decimal.Parse(Console.ReadLine());
            Console.WriteLine("CurrentBalance:"+Balance);
            Console.WriteLine("Enter Amount To Deposit: Rs");
            decimal depositAmount = decimal.Parse(Console.ReadLine());


          if (depositAmount > 0)
            {
                Balance+= depositAmount;

                Console.WriteLine("Your deposit was successful");
                Console.WriteLine("Updated Balance: Rs " + Balance);
            }
            else
            {
                Console.WriteLine("Invalid amount");
            }
        }

        static void ShowWithdrawalLogic()
        {
            //Console.Write("Enter the balance");
            decimal Balance = decimal.Parse(Console.ReadLine());
            Console.WriteLine("CurrentBalance:" + Balance);
            Console.WriteLine("Enter Amount To Withdraw: Rs");

            decimal withdrawalAmount = decimal.Parse(Console.ReadLine());

            if (withdrawalAmount > 0 && withdrawalAmount <= Balance)
            {
                Balance -= withdrawalAmount;

                Console.WriteLine("Withdrawal successful");
                Console.WriteLine("Remaining balance: Rs " + Balance);
            }
            else
            {
                Console.WriteLine("Invalid amount");
            }
        }
    }
}