using ProxmoxManager.Model.Models.Domain;
using ProxmoxManager.Model.Models.DTOs;
using Spectre.Console;

namespace ProxmoxManager.ConsoleUI.Helpers;

public class ConsoleInputHelper
{
    public static string ReadString(string prompt)
    {
        return AnsiConsole.Prompt(
            new TextPrompt<string>(prompt)
        );
    }
    public static int ReadInt(string prompt, int minValue = 0)
    {
        return AnsiConsole.Prompt(
            new TextPrompt<int>(prompt)
                .Validate(value =>
                    value >= minValue ? ValidationResult.Success() : 
                        ValidationResult.Error($"Input must be an integer greater than or equal to {minValue}"))
        );
    }

    public static bool ReadBool(string prompt)
    {
        return AnsiConsole.Confirm($"{prompt}: ");
    }
    public static T ReadChoice<T>(string title, IEnumerable<T> choices) where T : notnull
    {
        return AnsiConsole.Prompt(
            new SelectionPrompt<T>()
                .Title(title)
                .PageSize(10)
                .HighlightStyle(new Style(Color.Green))
                .AddChoices(choices)
        );
    }

    public static VirtualInstance ReadInstance(string title, IEnumerable<VirtualInstance> instances)
    {
        return AnsiConsole.Prompt(
            new SelectionPrompt<VirtualInstance>()
                .Title(title)
                .PageSize(10)
                .HighlightStyle(new Style(Color.Green))
                .UseConverter(instance => $"{instance.VmId} | {instance.Name}" +
                                          $"{instance.GetType().Name} | " +
                                          $"RAM {instance.AllocatedRamMb} MB | " +
                                          $"CPU {instance.AllocatedCores}")
                .AddChoices(instances)
            );
    }

    public static LxcContainerTemplateDto ReadLxcTemplate(string title, IEnumerable<LxcContainerTemplateDto> templates)
    {
        return AnsiConsole.Prompt(
            new SelectionPrompt<LxcContainerTemplateDto>()
                .Title(title)
                .PageSize(10)
                .HighlightStyle(new Style(Color.Green))
                .UseConverter(template => template.TemplateName)
                .AddChoices(templates)
        );
    }
}