using Backend.Application.Entities;
using Backend.Application.Interfaces;
using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Repositories;

public class PatientRepository : IPatientRepository
{
    private readonly AppDbContext _db;

    public PatientRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Patient> AddAsync(Patient patient)
    {
        _db.Patients.Add(patient);
        await _db.SaveChangesAsync();
        return patient;
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _db.Patients.FindAsync(id);
        if (entity is null) return;
        _db.Patients.Remove(entity);
        await _db.SaveChangesAsync();
    }

    public async Task<IEnumerable<Patient>> GetAllAsync()
    {
        return await _db.Patients.AsNoTracking().ToListAsync();
    }

    public async Task<Patient?> GetByIdAsync(int id)
    {
        return await _db.Patients.FindAsync(id);
    }

    public async Task UpdateAsync(Patient patient)
    {
        _db.Patients.Update(patient);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> IdentificationExistsAsync(string identification, int? excludeId = null)
    {
        if (excludeId.HasValue)
        {
            return await _db.Patients.AnyAsync(p => p.Identification == identification && p.Id != excludeId.Value);
        }
        return await _db.Patients.AnyAsync(p => p.Identification == identification);
    }
}
