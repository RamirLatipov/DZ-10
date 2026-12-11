using System.Collections;
namespace HomeworkCommon;
public class BankAccount : IDisposable
{
    private static int nextNumber = 1;
    public int Number { get; }
    public decimal Balance { get; private set; }
    public AccountType Type { get; }
    private readonly Queue transactions = new Queue();
    private bool disposed;
    internal BankAccount() : this(0, AccountType.Current) { }
    internal BankAccount(decimal balance) : this(balance, AccountType.Current) { }
    internal BankAccount(AccountType type) : this(0, type) { }
    internal BankAccount(decimal balance, AccountType type)
    {
        if (balance < 0) throw new ArgumentOutOfRangeException(nameof(balance));
        Number = nextNumber++; Balance = balance; Type = type;
    }
    public bool Deposit(decimal amount)
    {
        if (disposed || amount <= 0) return false;
        Balance += amount; transactions.Enqueue(new BankTransaction(amount)); return true;
    }
    public bool Withdraw(decimal amount)
    {
        if (disposed || amount <= 0 || amount > Balance) return false;
        Balance -= amount; transactions.Enqueue(new BankTransaction(-amount)); return true;
    }
    public bool TransferFrom(BankAccount source, decimal amount)
    {
        if (disposed || source == null || ReferenceEquals(this, source) || !source.Withdraw(amount)) return false;
        return Deposit(amount);
    }
    public void Dispose()
    {
        if (disposed) return;
        Directory.CreateDirectory("Transactions");
        using (StreamWriter writer = new StreamWriter(Path.Combine("Transactions", $"account-{Number}.txt"), true))
            foreach (BankTransaction transaction in transactions)
                writer.WriteLine($"{transaction.Date:yyyy-MM-dd HH:mm:ss}; {transaction.Amount}");
        transactions.Clear(); disposed = true;
        GC.SuppressFinalize(this);
    }
    // Для упражнения 12.1 сравниваем тип и баланс, не уникальный номер.
    public static bool operator ==(BankAccount? a, BankAccount? b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Balance == b.Balance && a.Type == b.Type;
    }
    public static bool operator !=(BankAccount? a, BankAccount? b) { return !(a == b); }
    public override bool Equals(object? obj) { return obj is BankAccount other && this == other; }
    public override int GetHashCode() { return HashCode.Combine(Balance, Type); }
    public override string ToString() { return $"Счёт №{Number}, тип: {Type}, баланс: {Balance}"; }
}
