using Backend.Application.DTOs;
using Backend.Application.Entities;
using Backend.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorRepository _repo;

    public DoctorsController(IDoctorRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll()
    {
        var items = await _repo.GetAllAsync();
        var dtos = items.Select(d => new DoctorDto
        {
            Id = d.Id,
            Name = d.Name,
            Specialty = d.Specialty
        });
        return Ok(dtos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DoctorDto>> GetById(int id)
    {
        var d = await _repo.GetByIdAsync(id);
        if (d is null) return NotFound(new { message = "Doctor no encontrado" });
        var dto = new DoctorDto
        {
            Id = d.Id,
            Name = d.Name,
            Specialty = d.Specialty
        };
        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<DoctorDto>> Create([FromBody] CreateDoctorDto input)
    {
        var entity = new Doctor
        {
            Name = input.Name,
            Specialty = input.Specialty
        };

        var created = await _repo.AddAsync(entity);

        var dto = new DoctorDto
        {
            Id = created.Id,
            Name = created.Name,
            Specialty = created.Specialty
        };

        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateDoctorDto input)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return NotFound(new { message = "Doctor no encontrado" });

        existing.Name = input.Name;
        existing.Specialty = input.Specialty;

        await _repo.UpdateAsync(existing);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return NotFound(new { message = "Doctor no encontrado" });

        await _repo.DeleteAsync(id);

        return NoContent();
    }
}