using System.Diagnostics;

namespace DelegateBankSystem;

public delegate void TransactionDelegate(string description, decimal amount);

public class BankAccount
{
    private TransactionDelegate onTransaction;

    public void Deposit(decimal amount)
    {
        ProcessTransaction("Deposit", amount, "Depositing");
    }

    public void Withdraw(decimal amount)
    {
        ProcessTransaction("Withdraw", amount, "Withdrawing");
    }

    private void ProcessTransaction(string description, decimal amount, string action)
    {
        Console.WriteLine($"{action} {amount} kr...");
        Console.WriteLine($"{description} completed!");
        
        onTransaction?.Invoke(description, amount);
    }

    public void TransactionDelegateHandler(TransactionDelegate handler)
    {
        onTransaction += handler;
    }
    
}