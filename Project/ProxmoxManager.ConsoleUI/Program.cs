using System.Text.Json;
using Spectre.Console;
using Microsoft.EntityFrameworkCore;
using ProxmoxManager.Model.Data;
using ProxmoxManager.ConsoleUI.Menus;
using ProxmoxManager.Model.Services;

#region Database
var options = new DbContextOptionsBuilder<ProxmoxDbContext>()
    .UseInMemoryDatabase("ProxmoxManager")
    .Options;
        
using var dbContext = new ProxmoxDbContext(options);
#endregion    

#region ServiceImport
    var service = new ProxmoxResourceManagerService(dbContext);
    try
    {
        string filePath = Path.Combine(AppContext.BaseDirectory, "gimmic_data.json");
        string jsonData = File.ReadAllText(filePath);

        bool status = service.ImportStatusFromJson(jsonData);
        bool instances = service.ImportInstancesFromJson(jsonData);
        bool storage = service.ImportStorageFromJson(jsonData);
        bool templates = service.ImportTemplateFromJson(jsonData);
        
        if(status && instances && storage && templates)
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