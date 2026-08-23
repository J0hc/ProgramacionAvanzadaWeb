using Backend.Application.DTOs;
using Backend.Application.Entities;
using Backend.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class AppointmentsController : ControllerBase
{
    private const string PastDateMessage = "La fecha y hora de la cita debe ser futura.";
    private const string DoctorConflictMessage = "El doctor ya tiene una cita programada para esa fecha y hora.";

    private readonly IAppointmentRepository _repo;
    private readonly IPatientRepository _patientRepo;
    private readonly IDoctorRepository _doctorRepo;

    public AppointmentsController(
        IAppointmentRepository repo,
        IPatientRepository patientRepo,
        IDoctorRepository doctorRepo)
    {
        _repo = repo;
        _patientRepo = patientRepo;
        _doctorRepo = doctorRepo;
    }

    private static AppointmentDto ToDto(Appointment a) => new()
    {
        Id = a.Id,
        PatientId = a.PatientId,
        PatientName = a.Patient?.Name ?? "",
        DoctorId = a.DoctorId,
        DoctorName = a.Doctor?.Name ?? "",
        AppointmentDate = a.AppointmentDate
    };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAll()
    {
        var items = await _repo.GetAllAsync();
        return Ok(items.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AppointmentDto>> GetById(int id)
    {
        var a = await _repo.GetByIdAsync(id);
        if (a is null) return NotFound(new { message = "Cita no encontrada" });
        return Ok(ToDto(a));
    }

    [HttpPost]
    public async Task<ActionResult<AppointmentDto>> Create([FromBody] CreateAppointmentDto input)
    {
        if (IsPastOrCurrentDate(input.AppointmentDate))
            return BadRequest(new { message = PastDateMessage });

        var patient = await _patientRepo.GetByIdAsync(input.PatientId);
        if (patient is null)
            return BadRequest(new { message = "El paciente seleccionado no existe" });

        var doctor = await _doctorRepo.GetByIdAsync(input.DoctorId);
        if (doctor is null)
            return BadRequest(new { message = "El doctor seleccionado no existe" });

        if (await _repo.ExistsConflictAsync(input.DoctorId, input.AppointmentDate))
            return BadRequest(new { message = DoctorConflictMessage });

        var entity = new Appointment
        {
            PatientId = input.PatientId,
            DoctorId = input.DoctorId,
            AppointmentDate = input.AppointmentDate
        };

        var created = await _repo.AddAsync(entity);
        created.Patient = patient;
        created.Doctor = doctor;

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, ToDto(created));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateAppointmentDto input)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return NotFound(new { message = "Cita no encontrada" });

        if (IsPastOrCurrentDate(input.AppointmentDate))
            return BadRequest(new { message = PastDateMessage });

        var patient = await _patientRepo.GetByIdAsync(input.PatientId);
        if (patient is null)
            return BadRequest(new { message = "El paciente seleccionado no existe" });

        var doctor = await _doctorRepo.GetByIdAsync(input.DoctorId);
        if (doctor is null)
            return BadRequest(new { message = "El doctor seleccionado no existe" });

        if (await _repo.ExistsConflictAsync(input.DoctorId, input.AppointmentDate, id))
            return BadRequest(new { message = DoctorConflictMessage });

        existing.PatientId = input.PatientId;
        existing.DoctorId = input.DoctorId;
        existing.AppointmentDate = input.AppointmentDate;

        await _repo.UpdateAsync(existing);

        return NoContent();
    }

    private static bool IsPastOrCurrentDate(DateTime appointmentDate)
    {
        return appointmentDate <= DateTime.Now;
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return NotFound(new { message = "Cita no encontrada" });

        await _repo.DeleteAsync(id);

        return NoContent();
    }
}
