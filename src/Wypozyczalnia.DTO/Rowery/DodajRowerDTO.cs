namespace Wypozyczalnia.DTO.Rowery;

public class DodajRowerDto {
    public string Nazwa { get; set; } = string.Empty;
    public decimal CenaZaGodzine {  get; set; }
    public bool CzyElektryczny {  get; set; }
}