using Microsoft.EntityFrameworkCore;
using OrvosiRendelo.API.Data;
using OrvosiRendelo.API.Exceptions;
using OrvosiRendelo.Shared.DTOs.Patients;

namespace OrvosiRendelo.API.Services;

public class PatientService(ApplicationDbContext context)
{
    public async Task<IEnumerable<PatientDto>> GetAllAsync()
    {
        return await context.Patients
            .AsNoTracking()
            .Select(patient => new PatientDto
            {
                Id = patient.Id,
                TAJ = patient.TAJ,
                Name = patient.Name,
                PhoneNumber = patient.PhoneNumber,
                BirthDate = patient.BirthDate,
                Address = patient.Address
            })
            .ToListAsync();
    }

    public async Task<PatientDto> GetByIdAsync(int id)
    {
        var patient = await context.Patients
            .AsNoTracking()
            .FirstOrDefaultAsync(patient => patient.Id == id);

        if (patient is null)
        {
            throw new PatientNotFoundException(id);
        }

        return new PatientDto
        {
            Id = patient.Id,
            TAJ = patient.TAJ,
            Name = patient.Name,
            PhoneNumber = patient.PhoneNumber,
            BirthDate = patient.BirthDate,
            Address = patient.Address
        };
    }
}