namespace Wypozyczalnia.DTO.Statystyki;

// klasa widokowa
public class StatystykaTypuRoweru {
    public string Typ { get; set; } = string.Empty;
    public int Liczba { get; set; }
    public decimal MinCena { get; set; }
    public decimal MaxCena { get; set; }
    public decimal SredniaCena { get; set; }

    public override string ToString() {
        return $"{Typ} : {Liczba} sztuk. cena/h od {MinCena} do {MaxCena} zł" +
            $", średnio {SredniaCena} zł";
    }
}