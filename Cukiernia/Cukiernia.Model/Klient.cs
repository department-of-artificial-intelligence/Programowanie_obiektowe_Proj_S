namespace Cukiernia.Model;

public class Klient : Uzytkownik
{
    public string AdresDostawy { get; set; } = string.Empty;
    public bool Rabaty { get; set; }

    public Klient() { }

    public Klient(int id, string imie, string nazwisko, string login, string haslo, bool rabaty, string adresDostawy = "")
        : base(id, imie, nazwisko, login, haslo)
    {
        Rabaty = rabaty;
        AdresDostawy = adresDostawy;
    }

    public override string PobierzOpisWiersza()
    {
        return $"{base.PobierzOpisWiersza()} | Rabat 15%: {(Rabaty ? "TAK" : "NIE")}";
    }
}
