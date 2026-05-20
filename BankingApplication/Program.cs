
    using System;

    class Program
    {
        static void Main(string[] args)
        {

        BankAccount account = new BankAccount();

        account.AccountHolder = "Selvan";
        account.AccountNumber = "12345";
        account.Balance = 5000;


        Console.WriteLine(account.AccountHolder);
        Console.WriteLine(account.AccountNumber);
        Console.WriteLine(account.Balance);
 
        string bankName = ("Bank of Ceylon");
            
            Console.Writeline("=====================");
            Console.WriteLine(bankName);
            Console.WriteLine("Welcome to our banking system!");
            Console.Writeline("=====================");
            Console.WriteLine(" 1. Check Blance");
            Console.WriteLine(" 2. Deposit Money");
            Console.WriteLine(" 3. Withdraw Money");
            Console.WriteLine(" 4. Exit");
            Console.WriteLine("======================");

        Console.WriteLine(bankName);

        string accountHolderName = "Selvan";
        Console.WriteLine("Account Holder: " + accountHolderName);

        Console.Write(" Enter account number");
        string accountNumber = Console.ReadLine();
        Console.WriteLine("Your Account Number is: " + accountNumber);

        decimal accountBalance = 5000;
        Console.WriteLine("Account Balance: $" + accountBalance);

        decimal accountBalance = 1500;
        Console.WriteLine("Balance: $" + accountBalance);

        Console.WriteLine("Account Holder: " + accountHolderName);

        Console.WriteLine("Account Number: " + accountNumber);

        Console.WriteLine("Current Balance: $" + accountBalance );

        Console.Write("Enter your name: ");

        string userName = Console.ReadLine();

        Console.WriteLine("Welcome, " + userName);

        Console.Write("Enter opening balance: ");

        decimal openingBlance = Convert.ToDecimal(Console.ReadLine());

        Console.WriteLine("Blance: $" + accountBalance.ToString("F2"));

        Console.Clear();

        
        //23,24
        Console.WriteLine("1. View Account");
        Console.WriteLine("2. Check Balance");
        Console.WriteLine("3. Deposit");
        Console.WriteLine("4. Withdraw");
        Console.WriteLine("5. Exit");


        //25
        Console.Write("Choose an option: ");

        //26
        string choice = Console.ReadLine();

        //27
        if (choice == "1")
        {
            Console.WriteLine("Viewing account details...");
        }

        //28,29,30,31,32
        if (choice == "1")
        {
            ViewAccountDetails();
        }
        else if (choice == "2")
        {
            CheckBalance();
        }
        else
        {
            Console.WriteLine("Invalid choice!");
        }

        //33
        switch (choice)
        {
            case "1":
                ViewAccountDetails();
                break;

            case "2":
                CheckBalance();
                break;

            default:
                Console.WriteLine("Invalid choice!");
                break;
        }

        //34
        Console.Write("Enter deposit amount: ");

        //35
        decimal amount = Convert.ToDecimal(Console.ReadLine());

        //36
        if (amount > 0)

        //37
        accountBalance += amount;


        //38
        Console.WriteLine(accountBalance);

        //39
        Console.WriteLine("Invalid deposit amount!");

        //40
        Console.Write("Enter withdrawal amount: ");

        //41
        if (amount > 0)

        //42
        if (amount <= accountBalance)

        //43
        accountBalance -= amount;

        //44
        Console.WriteLine(accountBalance);

        //45
        Console.WriteLine("Insufficient balance!");

        //46,47
        while

        //48
        isRunning = false;

        //49
        Console.ReadKey();

        //50
        Console.Clear();

        // 51 - Welcome Message Method
        static void ShowWelcomeMessage()
        {
            Console.WriteLine("========================");
            Console.WriteLine("      Bank of Ceylon");
            Console.WriteLine("Welcome to Banking System");
            Console.WriteLine("========================");
        }

        // 52 - Menu Display Method
        static void DisplayMenu()
        {
            Console.WriteLine("1. View Account");
            Console.WriteLine("2. Check Balance");
            Console.WriteLine("3. Deposit Money");
            Console.WriteLine("4. Withdraw Money");
            Console.WriteLine("5. Exit");
        }

        // 53 - Account Details Method
        static void ViewAccountDetails(BankAccount account)
        {
            Console.WriteLine("===== Account Details =====");
            Console.WriteLine("Account Holder : " + account.AccountHolder);
            Console.WriteLine("Account Number : " + account.AccountNumber);
            Console.WriteLine("Balance        : $" + account.Balance);
        }

        // Check Balance Method
        static void CheckBalance(BankAccount account)
        {
            Console.WriteLine("Current Balance: $" + account.Balance);
        }

        // 54 - Deposit Method
        static void DepositMoney(BankAccount account)
        {
            Console.Write("Enter deposit amount: ");
            decimal amount = Convert.ToDecimal(Console.ReadLine());

            if (amount > 0)
            {
                account.Balance += amount;
                Console.WriteLine("Deposit successful!");
                Console.WriteLine("New Balance: $" + account.Balance);
            }
            else
            {
                Console.WriteLine("Invalid deposit amount!");
            }
        }

        // 55 - Withdrawal Method
        static void WithdrawMoney(BankAccount account)
        {
            Console.Write("Enter withdrawal amount: ");
            decimal amount = Convert.ToDecimal(Console.ReadLine());

            if (amount > 0)
            {
                if (amount <= account.Balance)
                {
                    account.Balance -= amount;
                    Console.WriteLine("Withdrawal successful!");
                    Console.WriteLine("Remaining Balance: $" + account.Balance);
                }
                else
                {
                    Console.WriteLine("Insufficient balance!");
                }
            }
            else
            {
                Console.WriteLine("Invalid withdrawal amount!");
            }
        }
    }

    // 62
    public void Deposit(decimal amount)
    {
        Balance += amount;
    }

    // 63
    public bool Withdraw(decimal amount)
    {
        Balance -= amount;
        return true;
    }

    // 64
    bool success = account.Withdraw(500);

    // 65
    public decimal Balance { get; private set; }

    // 66
    account.Deposit(1000);
    account.Withdraw(500);


    // 67
    private List<string> transactions = new List<string>();

    // 68
        transactions.Add("Deposited: $" + amount);

    // 69
    transactions.Add("Withdrawn: $" + amount);

    // 70
    foreach (string transaction in transactions)
    {
        Console.WriteLine(transaction);
    }

    // 71
    Console.WriteLine("No transactions yet.");

    // 72
    BankAccount account = new BankAccount();

    // 73
    Console.WriteLine(account.Balance);

    // 74
    account.Deposit(1000);

    // 75
    account.Withdraw(500);

    // 76
    account.ShowTransactions();

    // 77
    isRunning = false;

    // 78
    Console.WriteLine("Invalid menu option!");

    // 79
    decimal.TryParse(Console.ReadLine(), out amount);

    // 80
    class BankAccount
    {
        public void Deposit(decimal amount)
        {
            Balance += amount;
        }
    }






Console.ReadKey();
        }
    }
