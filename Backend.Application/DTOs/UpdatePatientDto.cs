namespace Backend.Application.DTOs;

public class UpdatePatientDto
{
    public string Name { get; set; } = null!;
    public string Identification { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Email { get; set; } = null!;
}
