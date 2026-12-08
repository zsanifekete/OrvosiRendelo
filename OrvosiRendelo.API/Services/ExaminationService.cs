
using Microsoft.EntityFrameworkCore;
using OrvosiRendelo.API.Data;
using OrvosiRendelo.API.Entities;
using OrvosiRendelo.API.Exceptions;
using OrvosiRendelo.API.Services.Interfaces;
using OrvosiRendelo.Shared.DTOs.Examinations;
using OrvosiRendelo.Shared.Enums;

namespace OrvosiRendelo.API.Services;

public class ExaminationService(ApplicationDbContext context)
    : IExaminationService
{
    public async Task<IEnumerable<ExaminationDto>> GetAllAsync()
    {
        return await context.Examinations
            .AsNoTracking()
            .Select(examination => new ExaminationDto
            {
                Id = examination.Id,
                PatientTAJ = examination.PatientTAJ,
                Category = examination.Category,
                Severity = examination.Severity,
                Report = examination.Report,
                Status = examination.Status,
                PrescribedMedications = examination.PrescribedMedications
            })
            .ToListAsync();
    }

    public async Task<ExaminationDto> GetByIdAsync(int id)
    {
        var examination = await context.Examinations
            .AsNoTracking()
            .FirstOrDefaultAsync(examination => examination.Id == id);

        if (examination is null)
        {
            throw new ExaminationNotFoundException(id);
        }

        return new ExaminationDto
        {
            Id = examination.Id,
            PatientTAJ = examination.PatientTAJ,
            Category = examination.Category,
            Severity = examination.Severity,
            Report = examination.Report,
            Status = examination.Status,
            PrescribedMedications = examination.PrescribedMedications
        };
    }


    public async Task<ExaminationDto> CreateAsync(CreateExaminationDto dto)
    {
        var patientExists = await context.Patients
            .AnyAsync(patient => patient.TAJ == dto.PatientTAJ);

        if (!patientExists)
        {
            throw new PatientForExaminationNotFoundException(dto.PatientTAJ);
        }

        var examination = new Examination
        {
            PatientTAJ = dto.PatientTAJ,
            Category = dto.Category!.Value,
            Severity = dto.Severity!.Value,
            Report = dto.Report,
            Status = ExaminationStatus.Registered,
            PrescribedMedications = dto.PrescribedMedications
        };

        context.Examinations.Add(examination);

        await context.SaveChangesAsync();

        return new ExaminationDto
        {
            Id = examination.Id,
            PatientTAJ = examination.PatientTAJ,
            Category = examination.Category,
            Severity = examination.Severity,
            Report = examination.Report,
            Status = examination.Status,
            PrescribedMedications = examination.PrescribedMedications
        };
    }


    public async Task<ExaminationDto> UpdateAsync(int id, UpdateExaminationDto dto)
    {
        var examination = await context.Examinations
            .FirstOrDefaultAsync(examination => examination.Id == id);

        if (examination is null)
        {
            throw new ExaminationNotFoundException(id);
        }

        examination.Category = dto.Category!.Value;
        examination.Severity = dto.Severity!.Value;
        examination.Report = dto.Report;
        examination.PrescribedMedications = dto.PrescribedMedications;

        await context.SaveChangesAsync();

        return new ExaminationDto
        {
            Id = examination.Id,
            PatientTAJ = examination.PatientTAJ,
            Category = examination.Category,
            Severity = examination.Severity,
            Report = examination.Report,
            Status = examination.Status,
            PrescribedMedications = examination.PrescribedMedications
        };
    }

    public async Task DeleteAsync(int id)
    {
        var examination = await context.Examinations
            .FirstOrDefaultAsync(examination => examination.Id == id);

        if (examination is null)
        {
            throw new ExaminationNotFoundException(id);
        }

        context.Examinations.Remove(examination);

        await context.SaveChangesAsync();
    }

    public async Task UpdateStatusAsync(int id, UpdateExaminationStatusDto dto)
    {
        var examination = await context.Examinations
            .FirstOrDefaultAsync(examination => examination.Id == id);

        if (examination is null)
        {
            throw new ExaminationNotFoundException(id);
        }

        var expectedNextStatus = examination.Status switch
        {
            ExaminationStatus.Registered => ExaminationStatus.InProgress,
            ExaminationStatus.InProgress => ExaminationStatus.Examined,
            _ => (ExaminationStatus?)null
        };

        if (expectedNextStatus is null || dto.Status != expectedNextStatus)
        {
            throw new InvalidExaminationStatusTransitionException();
        }

        if (dto.Status == ExaminationStatus.Examined &&
            string.IsNullOrWhiteSpace(examination.Report))
        {
            throw new ExaminationReportRequiredException();
        }

        examination.Status = dto.Status!.Value;

        await context.SaveChangesAsync();
    }


    public async Task<int> GetEstimatedWaitingTimeAsync(int id)
    {
        var examination = await context.Examinations
            .AsNoTracking()
            .FirstOrDefaultAsync(examination => examination.Id == id);

        if (examination is null)
        {
            throw new ExaminationNotFoundException(id);
        }

        if (examination.Status == ExaminationStatus.Examined)
        {
            return 0;
        }

        var activeExaminationCount = await context.Examinations
            .CountAsync(examination =>
                examination.Status != ExaminationStatus.Examined);

        var baseWaitingTime = GetBaseWaitingTime(examination.Category);
        var severityMultiplier = GetSeverityMultiplier(examination.Severity);
        var workloadMultiplier = GetWorkloadMultiplier(activeExaminationCount);

        var estimatedWaitingTime =
            baseWaitingTime * severityMultiplier * workloadMultiplier;

        return (int)Math.Ceiling(estimatedWaitingTime);
    }


    private static double GetWorkloadMultiplier(int activeExaminationCount)
    {
        return activeExaminationCount switch
        {
            <= 2 => 1.0,
            <= 5 => 1.2,
            <= 7 => 1.4,
            _ => 2.0
        };
    }

    private static int GetBaseWaitingTime(ExaminationCategory category)
    {
        return category switch
        {
            ExaminationCategory.General => 15,
            ExaminationCategory.Control => 10,
            ExaminationCategory.Detailed => 30,
            _ => throw new ArgumentOutOfRangeException(nameof(category))
        };
    }

    private static double GetSeverityMultiplier(SeverityLevel severity)
    {
        return severity switch
        {
            SeverityLevel.Mild => 1.0,
            SeverityLevel.Moderate => 0.75,
            SeverityLevel.Urgent => 0.25,
            _ => throw new ArgumentOutOfRangeException(nameof(severity))
        };
    }
}
