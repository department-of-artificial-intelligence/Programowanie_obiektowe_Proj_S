using Project.UI.ConsoleApp.Common;

namespace Project.UI.ConsoleApp.Menus;

internal sealed class MainMenu : Menu
{
    public MainMenu(
        UsersMenu users,
        WalletsMenu wallets,
        CarsMenu cars,
        StationsMenu stations,
        SessionsMenu sessions,
        ReportsMenu reports)
    {
        Items =
        [
            new("Users", users.RunAsync, PauseAfter: false),
            new("Wallets", wallets.RunAsync, PauseAfter: false),
            new("Cars", cars.RunAsync, PauseAfter: false),
            new("Charging stations", stations.RunAsync, PauseAfter: false),
            new("Charging sessions", sessions.RunAsync, PauseAfter: false),
            new("Reports", reports.RunAsync, PauseAfter: false)
        ];
    }

    protected override string Title => "Electric Vehicle Charging";

    protected override string ExitText => "Exit";

    protected override IReadOnlyList<MenuItem> Items { get; }
}
