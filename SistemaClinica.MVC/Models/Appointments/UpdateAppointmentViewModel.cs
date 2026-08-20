using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SistemaClinica.MVC.Models.Appointments;

public class UpdateAppointmentViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un paciente.")]
    [Display(Name = "Paciente")]
    public int PatientId { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un doctor.")]
    [Display(Name = "Doctor")]
    public int DoctorId { get; set; }

    [Required(ErrorMessage = "La fecha y hora son obligatorias.")]
    [Display(Name = "Fecha y hora")]
    public DateTime AppointmentDate { get; set; }

    public IEnumerable<SelectListItem> Patients { get; set; }
        = new List<SelectListItem>();

    public IEnumerable<SelectListItem> Doctors { get; set; }
        = new List<SelectListItem>();
}