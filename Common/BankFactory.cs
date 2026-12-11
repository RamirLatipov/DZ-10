using System.Collections;
namespace HomeworkCommon;
public class BankFactory
{
    private readonly Hashtable accounts = new Hashtable();
    private int Save(BankAccount account) { accounts.Add(account.Number, account); return account.Number; }
    public int CreateAccount() { return Save(new BankAccount()); }
    public int CreateAccount(decimal balance) { return Save(new BankAccount(balance)); }
    public int CreateAccount(AccountType type) { return Save(new BankAccount(type)); }
    public int CreateAccount(decimal balance, AccountType type) { return Save(new BankAccount(balance, type)); }
    public BankAccount? GetAccount(int number) { return accounts[number] as BankAccount; }
    public bool CloseAccount(int number)
    {
        if (!accounts.ContainsKey(number)) return false;
        accounts.Remove(number); return true;
    }
}
