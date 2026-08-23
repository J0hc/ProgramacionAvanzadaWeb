using Backend.Application.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Data;

public class AppDbContext : IdentityDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Patient> Patients { get; set; } = null!;
    public DbSet<Doctor> Doctors { get; set; } = null!;
    public DbSet<Appointment> Appointments { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // MUY IMPORTANTE:
        // Esto configura las tablas de Identity.
        base.OnModelCreating(modelBuilder);

        // ============================
        // PATIENT
        // ============================
        modelBuilder.Entity<Patient>(b =>
        {
            b.ToTable("Patients");

            b.HasKey(p => p.Id);

            b.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            b.Property(p => p.Identification)
                .IsRequired()
                .HasMaxLength(20);

            b.HasIndex(p => p.Identification)
                .IsUnique();

            b.Property(p => p.Phone)
                .IsRequired()
                .HasMaxLength(20);

            b.Property(p => p.Email)
                .IsRequired()
                .HasMaxLength(100);
        });

        // ============================
        // DOCTOR
        // ============================
        modelBuilder.Entity<Doctor>(b =>
        {
            b.ToTable("Doctors");

            b.HasKey(d => d.Id);

            b.Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(100);

            b.Property(d => d.Specialty)
                .IsRequired()
                .HasMaxLength(100);
        });

        // ============================
        // APPOINTMENT
        // ============================
        modelBuilder.Entity<Appointment>(b =>
        {
            b.ToTable("Appointments");

            b.HasKey(a => a.Id);

            b.Property(a => a.AppointmentDate)
                .IsRequired();

            b.HasIndex(a => new { a.DoctorId, a.AppointmentDate })
                .IsUnique();

            b.HasOne(a => a.Patient)
                .WithMany()
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(a => a.Doctor)
                .WithMany()
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
