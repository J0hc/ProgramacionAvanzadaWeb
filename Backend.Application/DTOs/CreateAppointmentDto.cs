using System.ComponentModel.DataAnnotations;

namespace Backend.Application.DTOs;

public class CreateAppointmentDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un paciente válido.")]
    public int PatientId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un doctor válido.")]
    public int DoctorId { get; set; }

    public DateTime AppointmentDate { get; set; }
}
