using Spectre.Console;

namespace ProxmoxManager.ConsoleUI.Helpers;

public static class ConsoleMenuHelper
{
    public static T ShowMenu<T>(string title) where T : struct, Enum
    {
        return AnsiConsole.Prompt(
            new SelectionPrompt<T>()
                .Title($"[bold yellow]{title}: [/]")
                .AddChoices(Enum.GetValues<T>())
                .UseConverter(option => option.ToString())
        );
    }
}