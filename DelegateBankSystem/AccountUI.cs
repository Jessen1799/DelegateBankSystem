namespace DelegateBankSystem;

public class AccountUI
{
    public void OnTransaction(string description, decimal amount)
    {
        Console.WriteLine($"UI: Updated balance on {description} with {amount} kr");
    }
}