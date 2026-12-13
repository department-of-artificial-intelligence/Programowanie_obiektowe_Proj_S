using System.Collections.Generic;

namespace Cukiernia.Model;

public class Menager : Pracownik
{
    public List<Pracownik> Pracownicy { get; set; } = new List<Pracownik>();

    public Menager() { }

    public Menager(int id, string imie, string nazwisko, string login, string haslo, decimal wyplata, Dzial dzial)
        : base(id, imie, nazwisko, login, haslo, wyplata, dzial)
    {
    }
}
