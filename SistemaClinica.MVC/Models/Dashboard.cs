namespace SistemaClinica.MVC.Models;
public class Dashboard
{
    public int TotalPatients { get; set; }

    public int TotalDoctors { get; set; }

    public int TotalAppointments { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;
}