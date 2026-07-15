namespace Backend.Application.DTOs;

public class DoctorDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Specialty { get; set; } = null!;
}