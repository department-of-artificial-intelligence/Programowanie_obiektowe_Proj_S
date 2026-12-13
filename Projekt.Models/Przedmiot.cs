using Projekt.Models.Enums;

namespace Projekt.Models;


public class Przedmiot
{
    public int Id { get; set;}
    public string Name { get; private set;}
    public PoziomNauczania Level {get; private set;}

    public Przedmiot(string name, PoziomNauczania level)
    {
        Name = name;
        Level = level;
    }

}