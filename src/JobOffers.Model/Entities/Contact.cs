using JobOffers.Model.Enums;

namespace JobOffers.Model.Entities;

public class Contact
{
    public int Id { get; set; }
    public ContactType Type { get; set; }
    public string Value { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
}