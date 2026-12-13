namespace Projekt.Models;

public abstract class Osoba
{
    public int Id { get; protected set;}
    public string Name {get; protected set;}
    public string Surname { get; protected set;}
    public string Email { get; protected set;}

    protected Osoba(string name, string surname, string email)
    {
        Name = name;
        Surname = surname;
        Email = email;
    }

    protected Osoba(){}
}