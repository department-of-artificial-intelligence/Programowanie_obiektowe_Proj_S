namespace Cukiernia.Model;

public class Admin : Uzytkownik
{
    public decimal Wyplata { get; set; }
    public int PoziomUprawnien { get; set; }

    public Admin() { }

    public Admin(int id, string imie, string nazwisko, string login, string haslo, decimal wyplata, int poziomUprawnien)
        : base(id, imie, nazwisko, login, haslo)
    {
        Wyplata = wyplata;
        PoziomUprawnien = poziomUprawnien;
    }

    public override string PobierzOpisWiersza()
    {
        return $"{base.PobierzOpisWiersza()} | Wypłata: {Wyplata:C} | Poziom: {PoziomUprawnien}";
    }
}
