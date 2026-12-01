namespace week5;

class Program
{
    static void Main()
    {
        BankAccount account = new BankAccount("ACC101", 5000);

        Console.WriteLine("Account Number: " + account.AccountNumber);
        Console.WriteLine("Initial Balance: " + account.Balance);

        account.Deposit(2000);
        account.Withdraw(1000);

        Console.WriteLine("Remaining Balance: " + account.Balance);
    }
}