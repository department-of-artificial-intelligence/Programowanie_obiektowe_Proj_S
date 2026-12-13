using System.Collections.Generic;

namespace Cukiernia.Model;

public interface IZarzadzajacyKadra
{
    void UsunZSystemu(int idUzytkownika);
    List<Uzytkownik> PobierzZarzadzanych();
}
