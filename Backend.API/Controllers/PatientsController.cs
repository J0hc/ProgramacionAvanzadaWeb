using Backend.Application.DTOs;
using Backend.Application.Entities;
using Backend.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Backend.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class PatientsController : ControllerBase
{
    private readonly IPatientRepository _repo;

    public PatientsController(IPatientRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PatientDto>>> GetAll()
    {
        var items = await _repo.GetAllAsync();
        var dtos = items.Select(p => new PatientDto
        {
            Id = p.Id,
            Name = p.Name,
            Identification = p.Identification,
            Phone = p.Phone,
            Email = p.Email
        });
        return Ok(dtos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PatientDto>> GetById(int id)
    {
        var p = await _repo.GetByIdAsync(id);
        if (p is null) return NotFound(new { message = "Paciente no encontrado" });
        var dto = new PatientDto
        {
            Id = p.Id,
            Name = p.Name,
            Identification = p.Identification,
            Phone = p.Phone,
            Email = p.Email
        };
        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<PatientDto>> Create([FromBody] CreatePatientDto input)
    {
        if (await _repo.IdentificationExistsAsync(input.Identification))
        {
            return BadRequest(new { message = "La identificación ya está registrada" });
        }

        var entity = new Patient
        {
            Name = input.Name,
            Identification = input.Identification,
            Phone = input.Phone,
            Email = input.Email
        };

        var created = await _repo.AddAsync(entity);

        var dto = new PatientDto
        {
            Id = created.Id,
            Name = created.Name,
            Identification = created.Identification,
            Phone = created.Phone,
            Email = created.Email
        };

        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePatientDto input)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return NotFound(new { message = "Paciente no encontrado" });

        if (await _repo.IdentificationExistsAsync(input.Identification, id))
        {
            return BadRequest(new { message = "La identificación ya está registrada" });
        }

        existing.Name = input.Name;
        existing.Identification = input.Identification;
        existing.Phone = input.Phone;
        existing.Email = input.Email;

        await _repo.UpdateAsync(existing);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return NotFound(new { message = "Paciente no encontrado" });

        await _repo.DeleteAsync(id);

        return NoContent();
    }
}
