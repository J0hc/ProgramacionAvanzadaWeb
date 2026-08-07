namespace Backend.Application.Entities;

public class Patient
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Identification { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Email { get; set; } = null!;
}
