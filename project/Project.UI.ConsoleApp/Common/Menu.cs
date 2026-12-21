namespace Project.UI.ConsoleApp.Common;

internal sealed record MenuItem(
    string Title,
    Func<Task> Action,
    bool PauseAfter = true);

// A numbered menu. Item 0 always leaves the menu.
// Errors thrown by an action are shown to the user instead of crashing the app.
internal abstract class Menu
{
    protected abstract string Title { get; }

    protected abstract IReadOnlyList<MenuItem> Items { get; }

    protected virtual string ExitText => "Back";

    public async Task RunAsync()
    {
        while (true)
        {
            Render();

            int choice = ConsoleInput.ReadChoice("Select: ", 0, Items.Count);
            if (choice == 0)
                return;

            await ExecuteAsync(Items[choice - 1]);
        }
    }

    private void Render()
    {
        ConsoleOutput.Header(Title);

        for (int i = 0; i < Items.Count; i++)
            Console.WriteLine($"  {i + 1}. {Items[i].Title}");

        Console.WriteLine($"  0. {ExitText}");
        Console.WriteLine();
    }

    private static async Task ExecuteAsync(MenuItem item)
    {
        bool failed = false;

        try
        {
            await item.Action();
        }
        catch (Exception ex)
        {
            failed = true;
            ConsoleOutput.Error($"Error: {ex.Message}");
        }

        if (item.PauseAfter || failed)
            ConsoleOutput.Pause();
    }
}
