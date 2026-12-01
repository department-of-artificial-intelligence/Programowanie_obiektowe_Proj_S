namespace Wypozyczalnia.Model;

public class RowerMiejski : Rower {
    public RowerMiejski() { }
    public RowerMiejski(string nazwa, decimal cenaZaGodzine) : base(nazwa, cenaZaGodzine) { }

    public override decimal OplataDodatkowa => 0m;
}
