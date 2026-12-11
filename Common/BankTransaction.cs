namespace HomeworkCommon;
public class BankTransaction
{
    public readonly DateTime Date;
    public readonly decimal Amount;
    public BankTransaction(decimal amount) { Date = DateTime.Now; Amount = amount; }
}
