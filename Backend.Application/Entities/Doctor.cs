namespace Backend.Application.Entities;

public class Doctor
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Specialty { get; set; } = null!;
}
