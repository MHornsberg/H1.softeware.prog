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
                Console.WriteLine("Beløbet skal være større end 0.");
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
            Console.WriteLine("=========================");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Velkommen til Homer simpsons bank fillial");

            // Her Oprettes der en konto
            Console.Write("Indtast brugernavn: ");
            string name = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("ugyldigt brugernavn.");
                return;
            }

            Console.Write("Indtast kontonummer: ");
            string accountNumber = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(accountNumber))
            {
                Console.WriteLine("ugyldigt Kontonummer.");
                return;
            }

            BankAccount account = new BankAccount(name, accountNumber);

            // Her køre menuen med en while loop
            while (true)
            {
                Console.WriteLine("\nVælg en handling:");
                Console.WriteLine("1. Indsæt et beløb");
                Console.WriteLine("2. Hæv et beløb");
                Console.WriteLine("3. Vis kontooversigten");
                Console.WriteLine("4. Afslut");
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

                    case "3":
                        account.ShowAccountInfo();
                        break;

                    case "4":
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
