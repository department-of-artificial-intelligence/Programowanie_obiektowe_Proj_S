namespace CinemaNetworkManagement.Model;

public abstract class Person
{
    public int Id { get; private set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    protected Person(int id, string firstName, string lastName)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
    }

    public virtual string GenerateDescription() => $"ID: {Id} Imie: {FirstName} Nazwisko: {LastName}";
    public override string ToString() => GenerateDescription();
}
