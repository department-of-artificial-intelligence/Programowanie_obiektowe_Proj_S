namespace Wypozyczalnia.Model;

public class RowerElektryczny : Rower {
    public RowerElektryczny() { }
    public RowerElektryczny(string nazwa, decimal cenaZaGodzine) : base(nazwa, cenaZaGodzine) { }

    public override decimal OplataDodatkowa => 5m;
}