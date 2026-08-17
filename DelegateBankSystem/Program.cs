namespace DelegateBankSystem;

class Program
{
    static void Main(string[] args)
    {
        var account = new BankAccount();
        var logger = new TransactionLogger();
        var ui = new AccountUI();
        
        account.TransactionDelegateHandler(logger.OnTransaction);
        account.TransactionDelegateHandler(ui.OnTransaction);
        
        account.Withdraw(250);
        account.Deposit(500);
    }
}