
using Microsoft.EntityFrameworkCore;
using OrvosiRendelo.API.Entities;

namespace OrvosiRendelo.API.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Patient> Patients => Set<Patient>();

    public DbSet<Examination> Examinations => Set<Examination>();
}
