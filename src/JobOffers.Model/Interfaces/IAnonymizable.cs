namespace JobOffers.Model.Interfaces;

public interface IAnonymizable
{
    bool Anonymized { get; }
    
    void Anonymize();
}