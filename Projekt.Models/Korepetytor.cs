namespace Projekt.Models;

public class Korepetytor : Osoba
{
    public List<TerminDostepnosci> AvailableDates { get; private set;} = new();
    public decimal HourlyRate {get; set;}
    public int Id {get; private set;}

    public Przedmiot Przedmiot {get; set;}

    public Korepetytor(string name, string surname, string email, decimal hourlyRate, Przedmiot przedmiot): base(name, surname, email)
    {
        if(przedmiot == null)
        {
           throw new ArgumentNullException("Przedmiot nie może być null!");
            
        }
        HourlyRate = hourlyRate;
        Przedmiot = przedmiot;
    }

    private Korepetytor() { }
}