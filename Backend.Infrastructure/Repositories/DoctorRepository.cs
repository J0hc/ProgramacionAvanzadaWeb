using Backend.Application.Entities;
using Backend.Application.Interfaces;
using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Repositories;

public class DoctorRepository : IDoctorRepository
{
    private readonly AppDbContext _db;

    public DoctorRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Doctor> AddAsync(Doctor doctor)
    {
        _db.Doctors.Add(doctor);
        await _db.SaveChangesAsync();
        return doctor;
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _db.Doctors.FindAsync(id);
        if (entity is null) return;
        _db.Doctors.Remove(entity);
        await _db.SaveChangesAsync();
    }

    public async Task<IEnumerable<Doctor>> GetAllAsync()
    {
        return await _db.Doctors.AsNoTracking().ToListAsync();
    }

    public async Task<Doctor?> GetByIdAsync(int id)
    {
        return await _db.Doctors.FindAsync(id);
    }

    public async Task UpdateAsync(Doctor doctor)
    {
        _db.Doctors.Update(doctor);
        await _db.SaveChangesAsync();
    }
}