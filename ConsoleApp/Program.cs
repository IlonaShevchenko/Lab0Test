using ConsoleApp;

Account account = new Account();

Console.WriteLine($"Current balance = {account.balance}$.");

account.Deposit(500);

Console.WriteLine($"Current balance = {account.balance}$.");

int amount = 350;

if (account.Withdraw(amount))
{
    Console.WriteLine("Cash is withdrawn.");
    Console.WriteLine($"Current balance = {account.balance}$.");
}
else
    Console.WriteLine("Cash isn't withdrawn.");







