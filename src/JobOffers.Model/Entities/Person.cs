using JobOffers.Model.Enums;

namespace JobOffers.Model.Entities;

public abstract class Person
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public List<Contact> Contacts { get; set; } = [];
    public abstract Role Role { get; }

    public virtual string GetFullName() => $"{FirstName} {LastName}".Trim();
}