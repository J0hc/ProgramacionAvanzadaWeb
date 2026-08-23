using System.ComponentModel.DataAnnotations;

namespace Backend.Application.DTOs;

public class CreateDoctorDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "La especialidad es obligatoria.")]
    [StringLength(100, ErrorMessage = "La especialidad no puede superar los 100 caracteres.")]
    public string Specialty { get; set; } = null!;
}
