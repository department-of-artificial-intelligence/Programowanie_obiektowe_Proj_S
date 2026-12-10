using System.Text.Json;
using Spectre.Console;

using ProxmoxManager.Model.Models;
using ProxmoxManager.ConsoleUI.Menus;
using ProxmoxManager.Model.Services;

#region ServiceImport
    var service = new ProxmoxResourceManagerService();
    try
    {
        string filePath = Path.Combine(AppContext.BaseDirectory, "gimmic_data.json");
        string jsonData = File.ReadAllText(filePath);

        bool status = service.ImportStatusFromJson(jsonData);
        bool instances = service.ImportInstancesFromJson(jsonData);
        bool storage = service.ImportStorageFromJson(jsonData);
        if(status & instances & storage)
            AnsiConsole.MarkupLine("[green bold]Json imported successfully![/]");
        else
            AnsiConsole.MarkupLine("[red bold]Failed to import Json![/]");
    }catch (FileNotFoundException)
    {
        AnsiConsole.MarkupLine("[red]gimmic_data.json not found![/]");
    }
    catch (JsonException)
    {
        AnsiConsole.MarkupLine("[red]Invalid JSON file![/]");
    }
    catch (IOException ex)
    {
        AnsiConsole.MarkupLine($"[red]File reading error: {ex.Message}[/]");
    }
#endregion

    var mainMenu = new MainMenu(service);
    mainMenu.Show();