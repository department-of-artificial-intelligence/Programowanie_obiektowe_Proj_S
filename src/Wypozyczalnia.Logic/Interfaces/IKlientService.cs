using Wypozyczalnia.DTO.Klienci;


namespace Wypozyczalnia.Logic.Interfaces;

public interface IKlientService {
    List<KlientResult> PobierzWszystkich();
}