using Backend.Application.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Patient> Patients { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patient>(b =>
        {
            b.ToTable("Patients");
            b.HasKey(p => p.Id);
            b.Property(p => p.Name).IsRequired().HasMaxLength(100);
            b.Property(p => p.Identification).IsRequired().HasMaxLength(20);
            b.HasIndex(p => p.Identification).IsUnique();
            b.Property(p => p.Phone).IsRequired().HasMaxLength(20);
            b.Property(p => p.Email).IsRequired().HasMaxLength(100);
        });
    }
}
