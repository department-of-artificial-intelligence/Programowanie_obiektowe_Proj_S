namespace Projekt.Services.Uczen;

using Projekt.Models;
using Projekt.Models.Enums;

public class OcenaDto
{
    public double NumericGrade { get; set; }
    public string Description { get; set; } = "";
}

public class UczenDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Surname { get; set; } = "";
    public string Email { get; set; } = "";
    public PoziomNauczania PoziomNauczania { get; set; }
    public List<OcenaDto> Oceny { get; set; } = new();
}

public class CreateUczenDto
{
    public string Name { get; set; } = "";
    public string Surname { get; set; } = "";
    public string Email { get; set; } = "";
    public PoziomNauczania PoziomNauczania { get; set; }
    public List<OcenaDto> Oceny { get; set; } = new();
}

public static class UczenMapper
{
    public static UczenDto ToDto(Uczen uczen)
    {
        ArgumentNullException.ThrowIfNull(uczen);

        return new UczenDto
        {
            Id = uczen.Id,
            Name = uczen.Name,
            Surname = uczen.Surname,
            Email = uczen.Email,
            PoziomNauczania = uczen.PoziomNauczania,
            Oceny = uczen.Oceny.Select(ToDto).ToList()
        };
    }

    public static OcenaDto ToDto(Ocena ocena)
    {
        ArgumentNullException.ThrowIfNull(ocena);

        return new OcenaDto
        {
            NumericGrade = ocena.NumericGrade,
            Description = ocena.Descripiton
        };
    }

    public static Uczen ToEntity(CreateUczenDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return new Uczen(
            dto.Name,
            dto.Surname,
            dto.Email,
            dto.PoziomNauczania,
            dto.Oceny.Select(ToEntity).ToList());
    }

    public static Ocena ToEntity(OcenaDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return new Ocena(dto.NumericGrade, dto.Description);
    }
}