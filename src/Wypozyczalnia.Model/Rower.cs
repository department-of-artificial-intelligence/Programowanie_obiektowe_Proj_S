namespace Wypozyczalnia.Model;

using Wypozyczalnia.Utils.Abstractions;

public abstract class Rower : IPrintable {
    public int Id { get; set; }
    public string Nazwa { get; set; } = string.Empty;
    public decimal CenaZaGodzine { get; set; }
    public StatusRoweru Status { get; set; } = StatusRoweru.Dostepny;
    public abstract decimal OplataDodatkowa { get; }

    protected Rower() { }
    protected Rower(string nazwa, decimal cenaZaGodzine) {
        if (cenaZaGodzine <= 0)
            throw new ArgumentException("Cena musi być większa od 0.");
        Nazwa = nazwa;
        CenaZaGodzine = cenaZaGodzine;
    }

    public override string ToString() =>
        $"ID: {Id}\nROWER: {Nazwa} ({GetType().Name})\nCENA/H: {CenaZaGodzine} zł\nSTATUS: {Status}";
}