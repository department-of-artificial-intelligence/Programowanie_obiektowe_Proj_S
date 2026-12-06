namespace Project.Services.DTOs;

public class CreateCustomerDto
{
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
}
