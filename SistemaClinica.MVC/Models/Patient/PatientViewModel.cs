namespace SistemaClinica.MVC.Models.Patient;

public class PatientViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Identification { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}