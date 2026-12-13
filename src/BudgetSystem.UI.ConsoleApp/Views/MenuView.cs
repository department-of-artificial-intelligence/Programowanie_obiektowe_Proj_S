namespace BudgetSystem.UI.ConsoleApp.Views;

// klasa bazowa dla wszystkich menu konsolowych
public abstract class MenuView {
    protected abstract string Title { get; }
    protected abstract List<(string Key, string Label, Action Action)> Options { get; }
    protected virtual string ExitLabel => "Powrót";

    public void Show() {
        while (true) {
            ConsoleInput.Header(Title);
            BeforeMenu();
            Console.ForegroundColor = ConsoleColor.Green;
            foreach (var (key, label, _) in Options)
                Console.WriteLine($" {key}. {label}");
            Console.WriteLine($" 0. {ExitLabel}");
            Console.Write("Wybierz opcję: ");
            Console.ResetColor();

            string wybor = ConsoleInput.ReadLine().Trim();
            if (wybor == "0")
                return;

            var opcja = Options.FirstOrDefault(o => o.Key == wybor);
            if (opcja.Action is null) {
                ConsoleInput.Error("NIEZNANA OPCJA.");
                continue;
            }

            try {
                opcja.Action();
            }
            catch (Exception e) when (e is not EndOfStreamException) {
                ConsoleInput.Error($"Błąd: {e.InnerException?.Message ?? e.Message}");
            }
        }
    }

    // miejsce na dodatkowe informacje nad menu
    protected virtual void BeforeMenu() { }
}
