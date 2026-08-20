using System.ComponentModel.DataAnnotations;

namespace SistemaClinica.MVC.Models.Doctors;

public class UpdateDoctorViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    [Display(Name = "Nombre completo")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "La especialidad es obligatoria.")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    [Display(Name = "Especialidad")]
    public string Specialty { get; set; } = string.Empty;
}