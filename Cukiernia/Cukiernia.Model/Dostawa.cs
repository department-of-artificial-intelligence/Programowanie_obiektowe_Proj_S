using System;
using System.Collections.Generic;
using System.Linq;

namespace Cukiernia.Model;

public class Dostawa : IWyswietlalny
{
    public int ID { get; set; }
    public string Dostawca { get; set; } = string.Empty;
    public List<Skladnik> Skladniki { get; set; } = new List<Skladnik>();
    public DateTime DataDostawy { get; set; }

    public Dostawa() { }

    public Dostawa(int id, string dostawca, List<Skladnik> skladniki, DateTime dataDostawy)
    {
        ID = id;
        Dostawca = dostawca;
        Skladniki = skladniki ?? new List<Skladnik>();
        DataDostawy = dataDostawy;
    }

    public string wyswietlDostawe()
    {
        string listaSkladnikow = Skladniki != null
            ? string.Join(", ", Skladniki.Select(s => $"{s.Nazwa} ({s.Ilosc})"))
            : "Brak składników";

        return $"ID: {ID}, Dostawca: {Dostawca}, Data: {DataDostawy.ToShortDateString()}, Składniki: {listaSkladnikow}";
    }

    public string PobierzOpisWiersza()
    {
        return wyswietlDostawe();
    }
}
