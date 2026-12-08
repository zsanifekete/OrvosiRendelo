
using Microsoft.EntityFrameworkCore;
using OrvosiRendelo.API.Entities;

namespace OrvosiRendelo.API.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Patient> Patients => Set<Patient>();

    public DbSet<Examination> Examinations => Set<Examination>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.HasAlternateKey(p => p.TAJ);

            entity.Property(p => p.TAJ)
                .IsRequired()
                .HasMaxLength(11);

            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(p => p.PhoneNumber)
                .IsRequired()
                .HasMaxLength(30);

            entity.Property(patient => patient.BirthDate)
                .HasColumnType("date")
                .IsRequired();

            entity.Property(p => p.Address)
                .IsRequired()
                .HasMaxLength(250);
        });

        modelBuilder.Entity<Examination>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.PatientTAJ)
                .IsRequired()
                .HasMaxLength(11);

            entity.Property(e => e.Category)
                .IsRequired();

            entity.Property(e => e.Severity)
                .IsRequired();

            entity.Property(e => e.Report)
                .HasMaxLength(4000);

            entity.Property(e => e.Status)
                .IsRequired();

            entity.Property(e => e.PrescribedMedications)
                .HasMaxLength(2000);

            entity.HasOne(e => e.Patient)
                .WithMany(p => p.Examinations)
                .HasForeignKey(e => e.PatientTAJ)
                .HasPrincipalKey(p => p.TAJ)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
