using Wypozyczalnia.Model;

namespace Wypozyczalnia.Logic.Interfaces;

public interface ICennikService {
    decimal ObliczCene(Rower rower, TimeSpan czas);
}