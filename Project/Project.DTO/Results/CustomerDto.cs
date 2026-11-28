namespace Project.Services.DTOs;

public class CustomerDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public int LoyaltyPoints { get; set; }
    public string? Email { get; set; }
}
