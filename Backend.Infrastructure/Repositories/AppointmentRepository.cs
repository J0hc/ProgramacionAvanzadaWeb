using Backend.Application.Entities;
using Backend.Application.Interfaces;
using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly AppDbContext _db;

    public AppointmentRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Appointment> AddAsync(Appointment appointment)
    {
        _db.Appointments.Add(appointment);
        await _db.SaveChangesAsync();
        return appointment;
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _db.Appointments.FindAsync(id);
        if (entity is null) return;
        _db.Appointments.Remove(entity);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> ExistsConflictAsync(
        int doctorId,
        DateTime appointmentDate,
        int? excludeAppointmentId = null)
    {
        return await _db.Appointments.AnyAsync(a =>
            a.DoctorId == doctorId &&
            a.AppointmentDate == appointmentDate &&
            (!excludeAppointmentId.HasValue || a.Id != excludeAppointmentId.Value));
    }

    public async Task<IEnumerable<Appointment>> GetAllAsync()
    {
        return await _db.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .ToListAsync();
    }

    public async Task<Appointment?> GetByIdAsync(int id)
    {
        return await _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task UpdateAsync(Appointment appointment)
    {
        _db.Appointments.Update(appointment);
        await _db.SaveChangesAsync();
    }
}
