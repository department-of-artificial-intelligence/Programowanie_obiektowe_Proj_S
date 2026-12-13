using ProxmoxManager.ConsoleUI.Helpers;
using ProxmoxManager.Model.Models.Domain;
using ProxmoxManager.Model.Services;
using Spectre.Console;

namespace ProxmoxManager.ConsoleUI.Menus;

public class StorageMenu
{
    private readonly ProxmoxResourceManagerService _service;

    public StorageMenu(ProxmoxResourceManagerService service)
    {
        _service = service;
    }
    
    public void Show()
    {
        var node = _service.GetNodeStatus();

        if (node.StoragePools.Count == 0)
        {
            AnsiConsole.MarkupLine("[bold yellow]No storage pools found.[/]");
            return;
        }

        while (true)
        {
            ConsoleDisplayHelper.ShowStorageInfo(node);
            
            var choices = node.StoragePools
                .Select(storage => storage.Name)
                .ToList();
            
            choices.Add("Back");

            var selected = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title($"[bold yellow]Select Storage[/]")
                    .AddChoices(choices)
            );
        
            if(selected == "Back") 
                break;
            
            var selectedStorage = node.StoragePools
                .First(storage => storage.Name == selected);
            
            ConsoleDisplayHelper.ShowStorageContents(selectedStorage);
            
            AnsiConsole.MarkupLine("\n[grey]Naciśnij dowolny klawisz, aby kontynuować...[/]");
            Console.ReadKey(true);
            AnsiConsole.Clear();
        }
    }
}