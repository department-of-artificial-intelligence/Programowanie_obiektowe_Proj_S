using Project.DTO.Wallet;
using Project.Logic.Services;
using Project.UI.ConsoleApp.Common;

namespace Project.UI.ConsoleApp.Menus;

internal sealed class WalletsMenu : Menu
{
    private readonly WalletApplicationService _wallets;
    private readonly EntityPicker _picker;

    public WalletsMenu(WalletApplicationService wallets, EntityPicker picker)
    {
        _wallets = wallets;
        _picker = picker;

        Items =
        [
            new("Show balance", ShowBalanceAsync),
            new("Deposit", DepositAsync),
            new("Withdraw", WithdrawAsync),
            new("Transaction history", ShowTransactionsAsync)
        ];
    }

    protected override string Title => "Wallets";

    protected override IReadOnlyList<MenuItem> Items { get; }

    private async Task ShowBalanceAsync()
    {
        var user = await _picker.PickUserAsync();
        if (user == null)
            return;

        var wallet = await _wallets.GetByUserIdAsync(user.UserId);

        if (wallet == null)
            ConsoleOutput.Error("Wallet not found.");
        else
            Console.WriteLine($"Balance of {user.Name}: {wallet.Balance:F2}");
    }

    private async Task DepositAsync()
    {
        var user = await _picker.PickUserAsync();
        if (user == null)
            return;

        var wallet = await _wallets.DepositAsync(new WalletOperationDto
        {
            UserId = user.UserId,
            Amount = ConsoleInput.ReadPositiveDecimal("Amount to deposit")
        });

        ConsoleOutput.Success($"Deposit completed. New balance: {wallet.Balance:F2}");
    }

    private async Task WithdrawAsync()
    {
        var user = await _picker.PickUserAsync();
        if (user == null)
            return;

        bool withdrawn = await _wallets.WithdrawAsync(new WalletOperationDto
        {
            UserId = user.UserId,
            Amount = ConsoleInput.ReadPositiveDecimal("Amount to withdraw")
        });

        if (withdrawn)
            ConsoleOutput.Success("Withdrawal completed.");
        else
            ConsoleOutput.Error("Insufficient wallet balance.");
    }

    private async Task ShowTransactionsAsync()
    {
        var user = await _picker.PickUserAsync();
        if (user == null)
            return;

        var transactions = await _wallets.GetTransactionsAsync(user.UserId);

        if (transactions == null)
        {
            ConsoleOutput.Error("User not found.");
            return;
        }

        ConsoleOutput.PrintList(transactions, "No transactions yet.", transaction =>
            $"{transaction.CreatedAt.ToLocalTime():yyyy-MM-dd HH:mm}  " +
            $"{transaction.Type,-16} {transaction.Amount,10:F2}");
    }
}
