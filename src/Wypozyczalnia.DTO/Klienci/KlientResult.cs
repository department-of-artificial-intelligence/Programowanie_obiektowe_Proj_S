using Wypozyczalnia.Utils.Abstractions;

namespace Wypozyczalnia.DTO.Klienci;

public class KlientResult : IPrintable {
    public int Id { get; set; }
    public string Imie { get; set; } = string.Empty;

    public override string ToString() {
        return $"ID: {Id}: {Imie}";
    }
}