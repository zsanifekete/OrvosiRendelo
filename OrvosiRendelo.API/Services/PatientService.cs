using Microsoft.EntityFrameworkCore;
using OrvosiRendelo.API.Data;
using OrvosiRendelo.API.Exceptions;
using OrvosiRendelo.Shared.DTOs.Patients;
using OrvosiRendelo.API.Entities;
using OrvosiRendelo.API.Services.Interfaces;

namespace OrvosiRendelo.API.Services;

public class PatientService(ApplicationDbContext context) : IPatientService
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

    public async Task<PatientDto> CreateAsync(CreatePatientDto dto)
    {
        var existingPatient = await context.Patients
            .AnyAsync(patient => patient.TAJ == dto.TAJ);

        if (existingPatient)
        {
            throw new PatientAlreadyExistsException();
        }

        var patient = new Patient
        {
            TAJ = dto.TAJ,
            Name = dto.Name,
            PhoneNumber = dto.PhoneNumber,
            BirthDate = dto.BirthDate!.Value,
            Address = dto.Address
        };

        context.Patients.Add(patient);

        await context.SaveChangesAsync();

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

    public async Task<PatientDto> UpdateAsync(int id, UpdatePatientDto dto)
    {
        var patient = await context.Patients
            .FirstOrDefaultAsync(patient => patient.Id == id);

        if (patient is null)
        {
            throw new PatientNotFoundException(id);
        }

        patient.Name = dto.Name;
        patient.PhoneNumber = dto.PhoneNumber;
        patient.BirthDate = dto.BirthDate!.Value;
        patient.Address = dto.Address;

        await context.SaveChangesAsync();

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

    public async Task DeleteAsync(int id)
    {
        var patient = await context.Patients
            .FirstOrDefaultAsync(patient => patient.Id == id);

        if (patient is null)
        {
            throw new PatientNotFoundException(id);
        }

        var hasExaminations = await context.Examinations
            .AnyAsync(examination => examination.PatientTAJ == patient.TAJ);

        if (hasExaminations)
        {
            throw new PatientHasExaminationsException(id);
        }

        context.Patients.Remove(patient);

        await context.SaveChangesAsync();
    }
}