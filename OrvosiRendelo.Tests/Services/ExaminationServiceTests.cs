
using OrvosiRendelo.API.Entities;
using OrvosiRendelo.API.Exceptions;
using OrvosiRendelo.API.Services;
using OrvosiRendelo.Shared.Enums;
using OrvosiRendelo.Tests.TestHelpers;
using Xunit;
using Microsoft.EntityFrameworkCore;
using OrvosiRendelo.Shared.DTOs.Examinations;

namespace OrvosiRendelo.Tests.Services;

public class ExaminationServiceTests
{
    [Theory]
    [InlineData(2, 15)]
    [InlineData(3, 18)]
    [InlineData(5, 18)]
    [InlineData(6, 21)]
    [InlineData(7, 21)]
    [InlineData(8, 30)]
    public async Task GetEstimatedWaitingTimeAsync_WhenWorkloadChanges_ReturnsCorrectTime(
        int activeExaminationCount,
        int expectedWaitingTime)
    {
        await using var context = TestDbContextFactory.Create();

        var examination = new Examination
        {
            PatientTAJ = "123-456-789",
            Category = ExaminationCategory.General,
            Severity = SeverityLevel.Mild,
            Status = ExaminationStatus.Registered
        };

        context.Examinations.Add(examination);

        for (var i = 1; i < activeExaminationCount; i++)
        {
            context.Examinations.Add(new Examination
            {
                PatientTAJ = "123-456-789",
                Category = ExaminationCategory.General,
                Severity = SeverityLevel.Mild,
                Status = ExaminationStatus.InProgress
            });
        }

        await context.SaveChangesAsync();

        var service = new ExaminationService(context);

        var result = await service.GetEstimatedWaitingTimeAsync(examination.Id);

        Assert.Equal(expectedWaitingTime, result);
    }

    [Fact]
    public async Task GetEstimatedWaitingTimeAsync_WhenControlExaminationAndOneActive_ReturnsTenMinutes()
    {
        await using var context = TestDbContextFactory.Create();

        var examination = new Examination
        {
            PatientTAJ = "123-456-789",
            Category = ExaminationCategory.Control,
            Severity = SeverityLevel.Mild,
            Status = ExaminationStatus.Registered
        };

        context.Examinations.Add(examination);
        await context.SaveChangesAsync();

        var service = new ExaminationService(context);

        var result = await service.GetEstimatedWaitingTimeAsync(examination.Id);

        Assert.Equal(10, result);
    }

    [Fact]
    public async Task GetEstimatedWaitingTimeAsync_WhenDetailedModerateAndFourActive_Returns27Minutes()
    {
        await using var context = TestDbContextFactory.Create();

        var examination = new Examination
        {
            PatientTAJ = "123-456-789",
            Category = ExaminationCategory.Detailed,
            Severity = SeverityLevel.Moderate,
            Status = ExaminationStatus.Registered
        };

        context.Examinations.Add(examination);

        for (var i = 0; i < 3; i++)
        {
            context.Examinations.Add(new Examination
            {
                PatientTAJ = "123-456-789",
                Category = ExaminationCategory.General,
                Severity = SeverityLevel.Mild,
                Status = ExaminationStatus.Registered
            });
        }

        await context.SaveChangesAsync();

        var service = new ExaminationService(context);

        var result = await service.GetEstimatedWaitingTimeAsync(examination.Id);

        Assert.Equal(27, result);
    }

    [Fact]
    public async Task GetEstimatedWaitingTimeAsync_WhenExaminationIsAlreadyExamined_ReturnsZero()
    {
        await using var context = TestDbContextFactory.Create();

        var examination = new Examination
        {
            PatientTAJ = "123-456-789",
            Category = ExaminationCategory.General,
            Severity = SeverityLevel.Mild,
            Status = ExaminationStatus.Examined
        };

        context.Examinations.Add(examination);
        await context.SaveChangesAsync();

        var service = new ExaminationService(context);

        var result = await service.GetEstimatedWaitingTimeAsync(examination.Id);

        Assert.Equal(0, result);
    }

    [Fact]
    public async Task GetEstimatedWaitingTimeAsync_WhenExaminationDoesNotExist_ThrowsExaminationNotFoundException()
    {
        await using var context = TestDbContextFactory.Create();

        var service = new ExaminationService(context);

        await Assert.ThrowsAsync<ExaminationNotFoundException>(
            () => service.GetEstimatedWaitingTimeAsync(999));
    }


    [Fact]
    public async Task GetAllAsync_WhenNoExaminationsExist_ReturnsEmptyList()
    {
        await using var context = TestDbContextFactory.Create();

        var service = new ExaminationService(context);

        var result = await service.GetAllAsync();

        Assert.Empty(result);
    }


    [Fact]
    public async Task GetAllAsync_WhenExaminationsExist_ReturnsAllExaminations()
    {
        await using var context = TestDbContextFactory.Create();

        context.Examinations.AddRange(
            new Examination
            {
                PatientTAJ = "123-456-789",
                Category = ExaminationCategory.General,
                Severity = SeverityLevel.Mild,
                Status = ExaminationStatus.Registered
            },
            new Examination
            {
                PatientTAJ = "987-654-321",
                Category = ExaminationCategory.Detailed,
                Severity = SeverityLevel.Urgent,
                Status = ExaminationStatus.InProgress
            });

        await context.SaveChangesAsync();

        var service = new ExaminationService(context);

        var result = (await service.GetAllAsync()).ToList();

        Assert.Equal(2, result.Count);
        Assert.Contains(result, examination =>
            examination.PatientTAJ == "123-456-789" &&
            examination.Category == ExaminationCategory.General &&
            examination.EstimatedWaitingTime == 15);
        Assert.Contains(result, examination =>
            examination.PatientTAJ == "987-654-321" &&
            examination.Category == ExaminationCategory.Detailed &&
            examination.EstimatedWaitingTime == 8);
    }


    [Fact]
    public async Task GetByIdAsync_WhenExaminationExists_ReturnsExamination()
    {
        await using var context = TestDbContextFactory.Create();

        var examination = new Examination
        {
            PatientTAJ = "123-456-789",
            Category = ExaminationCategory.Detailed,
            Severity = SeverityLevel.Moderate,
            Report = "Kontroll szükséges.",
            Status = ExaminationStatus.InProgress,
            PrescribedMedications = "Gyógyszer A"
        };

        context.Examinations.Add(examination);
        await context.SaveChangesAsync();

        var service = new ExaminationService(context);

        var result = await service.GetByIdAsync(examination.Id);

        Assert.Equal(examination.Id, result.Id);
        Assert.Equal("123-456-789", result.PatientTAJ);
        Assert.Equal(ExaminationCategory.Detailed, result.Category);
        Assert.Equal(SeverityLevel.Moderate, result.Severity);
        Assert.Equal("Kontroll szükséges.", result.Report);
        Assert.Equal(ExaminationStatus.InProgress, result.Status);
        Assert.Equal("Gyógyszer A", result.PrescribedMedications);
    }


    [Fact]
    public async Task GetByIdAsync_WhenExaminationDoesNotExist_ThrowsExaminationNotFoundException()
    {
        await using var context = TestDbContextFactory.Create();

        var service = new ExaminationService(context);

        await Assert.ThrowsAsync<ExaminationNotFoundException>(
            () => service.GetByIdAsync(999));
    }


    [Fact]
    public async Task CreateAsync_WhenExaminationIsValid_CreatesExamination()
    {
        await using var context = TestDbContextFactory.Create();

        var patient = new Patient
        {
            TAJ = "123-456-789",
            Name = "Teszt Elek",
            PhoneNumber = "+36301234567",
            BirthDate = new DateTime(1995, 5, 15),
            Address = "4024 Debrecen, Teszt utca 10."
        };

        context.Patients.Add(patient);
        await context.SaveChangesAsync();

        var dto = new OrvosiRendelo.Shared.DTOs.Examinations.CreateExaminationDto
        {
            PatientTAJ = patient.TAJ,
            Category = ExaminationCategory.General,
            Severity = SeverityLevel.Moderate,
            Report = "Kezdeti vizsgálati megjegyzés.",
            PrescribedMedications = "Gyógyszer A"
        };

        var service = new ExaminationService(context);

        var result = await service.CreateAsync(dto);

        Assert.True(result.Id > 0);
        Assert.Equal(patient.TAJ, result.PatientTAJ);
        Assert.Equal(ExaminationCategory.General, result.Category);
        Assert.Equal(SeverityLevel.Moderate, result.Severity);
        Assert.Equal("Kezdeti vizsgálati megjegyzés.", result.Report);
        Assert.Equal(ExaminationStatus.Registered, result.Status);
        Assert.Equal("Gyógyszer A", result.PrescribedMedications);

        Assert.Equal(1, await context.Examinations.CountAsync());
    }


    [Fact]
    public async Task CreateAsync_WhenPatientDoesNotExist_ThrowsPatientForExaminationNotFoundException()
    {
        await using var context = TestDbContextFactory.Create();

        var dto = new OrvosiRendelo.Shared.DTOs.Examinations.CreateExaminationDto
        {
            PatientTAJ = "123-456-789",
            Category = ExaminationCategory.General,
            Severity = SeverityLevel.Mild
        };

        var service = new ExaminationService(context);

        await Assert.ThrowsAsync<PatientForExaminationNotFoundException>(
            () => service.CreateAsync(dto));

        Assert.Empty(context.Examinations);
    }


    [Fact]
    public async Task UpdateAsync_WhenExaminationExists_UpdatesExamination()
    {
        await using var context = TestDbContextFactory.Create();

        var examination = new Examination
        {
            PatientTAJ = "123-456-789",
            Category = ExaminationCategory.General,
            Severity = SeverityLevel.Mild,
            Status = ExaminationStatus.InProgress
        };

        context.Examinations.Add(examination);
        await context.SaveChangesAsync();

        var dto = new UpdateExaminationDto
        {
            Category = ExaminationCategory.Detailed,
            Severity = SeverityLevel.Urgent,
            Report = "Részletes kivizsgálás szükséges.",
            PrescribedMedications = "Gyógyszer B"
        };

        var service = new ExaminationService(context);

        var result = await service.UpdateAsync(examination.Id, dto);

        Assert.Equal(ExaminationCategory.Detailed, result.Category);
        Assert.Equal(SeverityLevel.Urgent, result.Severity);
        Assert.Equal("Részletes kivizsgálás szükséges.", result.Report);
        Assert.Equal("Gyógyszer B", result.PrescribedMedications);

        // A beteg TAJ-száma és a státusz nem változhat.
        Assert.Equal("123-456-789", result.PatientTAJ);
        Assert.Equal(ExaminationStatus.InProgress, result.Status);
    }

    [Fact]
    public async Task UpdateAsync_WhenExaminedExaminationHasBlankReport_ThrowsAndPreservesReport()
    {
        await using var context = TestDbContextFactory.Create();

        var examination = new Examination
        {
            PatientTAJ = "123-456-789",
            Category = ExaminationCategory.General,
            Severity = SeverityLevel.Mild,
            Report = "Meglévő zárójelentés.",
            Status = ExaminationStatus.Examined
        };

        context.Examinations.Add(examination);
        await context.SaveChangesAsync();

        var dto = new UpdateExaminationDto
        {
            Category = ExaminationCategory.Detailed,
            Severity = SeverityLevel.Urgent,
            Report = "   ",
            PrescribedMedications = "Gyógyszer B"
        };

        var service = new ExaminationService(context);

        await Assert.ThrowsAsync<ExaminationReportRequiredException>(
            () => service.UpdateAsync(examination.Id, dto));

        var savedExamination = await context.Examinations
            .AsNoTracking()
            .SingleAsync(item => item.Id == examination.Id);

        Assert.Equal("Meglévő zárójelentés.", savedExamination.Report);
        Assert.Equal(ExaminationStatus.Examined, savedExamination.Status);
    }

    [Fact]
    public async Task UpdateAsync_WhenExaminationDoesNotExist_ThrowsExaminationNotFoundException()
    {
        await using var context = TestDbContextFactory.Create();

        var dto = new UpdateExaminationDto
        {
            Category = ExaminationCategory.General,
            Severity = SeverityLevel.Mild
        };

        var service = new ExaminationService(context);

        await Assert.ThrowsAsync<ExaminationNotFoundException>(
            () => service.UpdateAsync(999, dto));
    }


    [Fact]
    public async Task DeleteAsync_WhenExaminationExists_DeletesExamination()
    {
        await using var context = TestDbContextFactory.Create();

        var examination = new Examination
        {
            PatientTAJ = "123-456-789",
            Category = ExaminationCategory.General,
            Severity = SeverityLevel.Mild,
            Status = ExaminationStatus.Registered
        };

        context.Examinations.Add(examination);
        await context.SaveChangesAsync();

        var service = new ExaminationService(context);

        await service.DeleteAsync(examination.Id);

        Assert.Empty(context.Examinations);
    }


    [Fact]
    public async Task DeleteAsync_WhenExaminationDoesNotExist_ThrowsExaminationNotFoundException()
    {
        await using var context = TestDbContextFactory.Create();

        var service = new ExaminationService(context);

        await Assert.ThrowsAsync<ExaminationNotFoundException>(
            () => service.DeleteAsync(999));
    }

    [Fact]
    public async Task UpdateStatusAsync_WhenRegisteredAndNextStatusIsInProgress_UpdatesStatus()
    {
        await using var context = TestDbContextFactory.Create();

        var examination = new Examination
        {
            PatientTAJ = "123-456-789",
            Category = ExaminationCategory.General,
            Severity = SeverityLevel.Mild,
            Status = ExaminationStatus.Registered
        };

        context.Examinations.Add(examination);
        await context.SaveChangesAsync();

        var dto = new UpdateExaminationStatusDto
        {
            Status = ExaminationStatus.InProgress
        };

        var service = new ExaminationService(context);

        await service.UpdateStatusAsync(examination.Id, dto);

        Assert.Equal(ExaminationStatus.InProgress, examination.Status);
    }

    [Fact]
    public async Task UpdateStatusAsync_WhenInProgressAndReportExists_UpdatesStatusToExamined()
    {
        await using var context = TestDbContextFactory.Create();

        var examination = new Examination
        {
            PatientTAJ = "123-456-789",
            Category = ExaminationCategory.General,
            Severity = SeverityLevel.Mild,
            Report = "A vizsgálat sikeresen lezárult.",
            Status = ExaminationStatus.InProgress
        };

        context.Examinations.Add(examination);
        await context.SaveChangesAsync();

        var dto = new UpdateExaminationStatusDto
        {
            Status = ExaminationStatus.Examined
        };

        var service = new ExaminationService(context);

        await service.UpdateStatusAsync(examination.Id, dto);

        Assert.Equal(ExaminationStatus.Examined, examination.Status);
    }

    [Fact]
    public async Task UpdateStatusAsync_WhenReportIsMissing_ThrowsExaminationReportRequiredException()
    {
        await using var context = TestDbContextFactory.Create();

        var examination = new Examination
        {
            PatientTAJ = "123-456-789",
            Category = ExaminationCategory.General,
            Severity = SeverityLevel.Mild,
            Status = ExaminationStatus.InProgress
        };

        context.Examinations.Add(examination);
        await context.SaveChangesAsync();

        var dto = new UpdateExaminationStatusDto
        {
            Status = ExaminationStatus.Examined
        };

        var service = new ExaminationService(context);

        await Assert.ThrowsAsync<ExaminationReportRequiredException>(
            () => service.UpdateStatusAsync(examination.Id, dto));

        Assert.Equal(ExaminationStatus.InProgress, examination.Status);
    }

    [Fact]
    public async Task UpdateStatusAsync_WhenStatusTransitionIsInvalid_ThrowsInvalidExaminationStatusTransitionException()
    {
        await using var context = TestDbContextFactory.Create();

        var examination = new Examination
        {
            PatientTAJ = "123-456-789",
            Category = ExaminationCategory.General,
            Severity = SeverityLevel.Mild,
            Status = ExaminationStatus.Registered
        };

        context.Examinations.Add(examination);
        await context.SaveChangesAsync();

        var dto = new UpdateExaminationStatusDto
        {
            Status = ExaminationStatus.Examined
        };

        var service = new ExaminationService(context);

        await Assert.ThrowsAsync<InvalidExaminationStatusTransitionException>(
            () => service.UpdateStatusAsync(examination.Id, dto));

        Assert.Equal(ExaminationStatus.Registered, examination.Status);
    }

    [Fact]
    public async Task UpdateStatusAsync_WhenExaminationDoesNotExist_ThrowsExaminationNotFoundException()
    {
        await using var context = TestDbContextFactory.Create();

        var dto = new UpdateExaminationStatusDto
        {
            Status = ExaminationStatus.InProgress
        };

        var service = new ExaminationService(context);

        await Assert.ThrowsAsync<ExaminationNotFoundException>(
            () => service.UpdateStatusAsync(999, dto));
    }


}
