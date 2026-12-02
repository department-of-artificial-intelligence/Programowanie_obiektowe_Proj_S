using Wypozyczalnia.Model;

namespace Wypozyczalnia.Logic.Interfaces;

public interface IKlientService {
    List<Klient> PobierzWszystkich();
}