namespace Banksystem
{
    // Banksystem
    public class BankAccount
    {
        public string AccountHolder { get; private set; }
        public string AccountNumber { get; private set; }
        public decimal Balance { get; private set; }

        // Hovede konstruktionen for banksystemet
        public BankAccount(string holder, string number)
        {
            AccountHolder = holder;
            AccountNumber = number;
        }
        //INPUT VALIDERING
        private bool ValidateAmount(decimal amount)
        {
            if (amount <= 100)
            {
                Console.WriteLine("Beløbet skal være < end 100.");
                return false;
            }
            return true;
        }
        // Indsæt et beløb
        public void Deposit(decimal amount)
        {
            if (!ValidateAmount(amount))
                return;
            
            Balance += amount;
            Console.WriteLine($"Indsat {amount:C}. Ny saldo: {Balance:C}");
        }

        // Hæv et beløb
        public void Withdraw(decimal amount)
        {
            if (!ValidateAmount(amount))
                return;
            
            if (amount > Balance)
            {
                Console.WriteLine("Ikke nok penge på kontoen.");
                return;
            }
            Balance -= amount;
            Console.WriteLine($"Hævet {amount:C}. Ny saldo: {Balance:C}");
        }

        // Viser kontooversigten
        public void ShowAccountInfo()
        {
            Console.WriteLine("=== Konto Information ===");
            Console.WriteLine($"Kontohaver: {AccountHolder}");
            Console.WriteLine($"Kontonummer: {AccountNumber}");
            Console.WriteLine($"Saldo: {Balance:C}");
        }
    }

    public class User
    {
        public string Username { get; private set; }
        public string Password { get; private set; }
        public List<BankAccount> Accounts { get; private set; }

        public User(string username, string password)
        {
            Username = username;
            Password = password;

            Accounts = new List<BankAccount>();
        }
    }
    class Program
    {
        static void Main()
        {

            Console.WriteLine("Velkommen til Homer simpsons bank fillial");
            
            // STEP 3 - Bruger array
            User[] users = new User[3];

            users[0] = new User("bruger1", "1234");
            users[1] = new User("bruger2", "7913");
            users[2] = new User("bruger3", "0000");

            Console.Write("Indtast brugernavn: ");
            string username = Console.ReadLine()?.Trim();

            Console.Write("Indtast adgangskode: ");
            string password = Console.ReadLine()?.Trim();

            User? loggedInUser = Array.Find(users, u =>
                u.Username == username &&
                u.Password == password);

            // validering af login
            if (loggedInUser == null)
            {
                Console.WriteLine("Ugyldigt brugernavn eller adgangskode.");
                return;
            }

            // Hent navnet fra den fundne bruger
            string name = loggedInUser.Username;

            // kontooprettelse
            Console.Write("Indtast kontonummer: ");
            string accountNumber = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(accountNumber))
            {
                Console.WriteLine("ugyldigt Kontonummer.");
                return;
            }
            //opretter liste til flere kontoere
            List<BankAccount> accounts = new List<BankAccount>();

            BankAccount account = new BankAccount(name, accountNumber);
            accounts.Add(account);

            // Her køre menuen med en while loop
            while (true)
            {
                Console.WriteLine("\nVælg en handling:");
                Console.WriteLine("1. Indsæt et beløb");
                Console.WriteLine("2. Hæv et beløb");
                Console.WriteLine("3. Vis kontooversigten");
                Console.WriteLine("4. Opret Konto");
                Console.WriteLine("5. Slet Konto");
                Console.WriteLine("6. overføre beløb");
                Console.WriteLine("7. Afslut");
                Console.Write("Vælg: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.Write("Indtast beløb: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal depositAmount))
                            account.Deposit(depositAmount);
                        else
                            Console.WriteLine("Ugyldigt beløb.");
                        break;

                    case "2":
                        Console.Write("Indtast beløb: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal withdrawAmount))
                            account.Withdraw(withdrawAmount);
                        else
                            Console.WriteLine("Ugyldigt beløb.");
                        break;

                    case "3": // Vis kontooversigten
                        int i = 0;

                        while (i < accounts.Count)
                        {
                            accounts[i].ShowAccountInfo();
                            i++;
                        }

                        break;

                    case "4": // Opret en ny konto
                        Console.Write("Indtast Kontonummer: ");
                        string newAccountNumber = Console.ReadLine()?.Trim();
                        BankAccount newAccount = new BankAccount(name, newAccountNumber);
                        accounts.Add(newAccount);
                        break;

                    case "5": // Slet en konto
                        Console.Write("Vælg kontonummer der skal slettes: ");
                        string deleteAccountNumber = Console.ReadLine()?.Trim() ?? "";

                       int j = 0;
                       while (j < accounts.Count)
                        {
                            if (accounts[j].AccountNumber == deleteAccountNumber)
                            {
                                if (accounts[j].Balance == 0)
                                {
                                    accounts.RemoveAt(j);
                                }
                                break;
                            }
                            j++;
                        }

                        break;
                    
                    case "6": // Overfør beløb mellem konti
                        BankAccount? fromAccount = null;
                        BankAccount? toAccount = null;
                        Console.Write("Overfør fra kontonummer: ");
                        string fromAccountNumber = Console.ReadLine()?.Trim() ?? "";
                        
                        Console.Write("Overfør til kontonummer: ");
                        string toAccountNumber = Console.ReadLine()?.Trim() ?? "";
                        
                        int k = 0;

                        while (k < accounts.Count)
                        {
                            if (accounts[k].AccountNumber == fromAccountNumber) // Find afsenderkontoen
                            {
                                fromAccount = accounts[k]; 
                            }
                            if (accounts[k].AccountNumber == toAccountNumber) // Find modtagerkontoen
                            {
                                toAccount = accounts[k];
                            }

                            k++;
                        }
                        if (fromAccount != null
                        && toAccount != null
                        && fromAccount != toAccount)
                        {
                            Console.Write("Indtast beløb der skal overføres: ");

                            if (decimal.TryParse(Console.ReadLine(), out decimal transferAmount)
                            && transferAmount >= 100
                            && fromAccount.Balance >= transferAmount)
                            {
                                fromAccount.Withdraw(transferAmount);
                                toAccount.Deposit(transferAmount);
                                Console.WriteLine("Overførsel gennemført.");
                            }
                            else
                            {
                                Console.WriteLine("Ugyldigt beløb eller utilstrækkelig saldo.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("En eller begge kontonumre er ugyldige.");
                        }
                        
                        break;

                    case "7":
                        Console.WriteLine("På gensyn. Farvel!");
                        return;

                    default:
                        Console.WriteLine("Ugyldigt valg.");
                        break;
                }
            }
        }
    }
}