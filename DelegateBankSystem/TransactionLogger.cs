namespace DelegateBankSystem;

public class TransactionLogger
{
    public void OnTransaction(string description, decimal amount)
    {
        Console.WriteLine($"LOG: {description} of {amount} kr registered.");
    }
}