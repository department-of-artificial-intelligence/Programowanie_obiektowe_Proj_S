namespace BudgetSystem.Model;

using BudgetSystem.Utils.Abstractions;

public class Account : IPrintable {
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public Currency Currency { get; set; } = Currency.PLN;

    public List<Transaction> Transactions { get; set; } = [];

    public Account() { }
    public Account(string name, decimal initialBalance, Currency currency = Currency.PLN) {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nazwa konta nie może być pusta.");
        if (initialBalance < 0)
            throw new ArgumentException("Saldo początkowe nie może być ujemne.");
        Name = name.Trim();
        Balance = initialBalance;
        Currency = currency;
    }

    public void Deposit(decimal amount) {
        if (amount <= 0)
            throw new ArgumentException("Kwota wpłaty musi być większa od 0.");
        Balance += amount;
    }

    public void Withdraw(decimal amount) {
        if (amount <= 0)
            throw new ArgumentException("Kwota wypłaty musi być większa od 0.");
        if (amount > Balance)
            throw new InvalidOperationException($"Niewystarczające środki na koncie '{Name}' (saldo: {Balance:N2} {Currency}).");
        Balance -= amount;
    }

    // księgowanie transakcji na koncie (wydatek może zejść poniżej zera - debet)
    public void Apply(Transaction transaction) => Balance += transaction.BalanceEffect;

    // cofnięcie transakcji (np. przy usuwaniu)
    public void Revert(Transaction transaction) => Balance -= transaction.BalanceEffect;

    public override string ToString() =>
        $"ID: {Id}\nKONTO: {Name}\nSALDO: {Balance:N2} {Currency}";
}
