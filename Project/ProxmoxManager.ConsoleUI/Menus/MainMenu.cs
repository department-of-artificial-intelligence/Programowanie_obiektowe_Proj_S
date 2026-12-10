using ProxmoxManager.ConsoleUI.Helpers;
using ProxmoxManager.Model.Services;
using Spectre.Console;

namespace ProxmoxManager.ConsoleUI.Menus;

public class MainMenu
{
    private readonly ProxmoxResourceManagerService _service;

    public MainMenu(ProxmoxResourceManagerService service)
    {
        _service = service;
    }

    public void Show()
    {
        bool isRunning = true;

        while (isRunning)
        {
            MainMenuOption choice = ConsoleMenuHelper.ShowMenu<MainMenuOption>("Main Menu");
            
            switch(choice)
            {
                case MainMenuOption.Hardware:
                    AnsiConsole.Clear();
                    new HardwareMenu(_service).Show();
                    break;
                case MainMenuOption.Instances:
                    AnsiConsole.Clear();
                    new InstanceMenu(_service).Show();
                    break;
                case MainMenuOption.Storage:
                    AnsiConsole.Clear();
                    new StorageMenu(_service).Show();
                    break;
                case MainMenuOption.Exit:
                    isRunning = false;
                    break;
            }
        }
    }
}