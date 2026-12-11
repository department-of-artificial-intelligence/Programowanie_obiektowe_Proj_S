using Wypozyczalnia.Utils.Abstractions;

namespace Wypozyczalnia.DTO.Rowery;

public class RowerResult : IPrintable {
    public int Id { get; set; }
    public string Nazwa { get; set; } = string.Empty;
    public decimal CenaZaGodzine {  get; set; }
    public string Typ { get; set; } = string.Empty;
    public string Status {  get; set; } = string.Empty;

    public override string ToString() => $"ID {Id}: {Nazwa} ({Typ}), {CenaZaGodzine} zł/h {Status}";
}