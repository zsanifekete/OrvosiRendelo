
using OrvosiRendelo.API.Entities;
using OrvosiRendelo.API.Exceptions;
using OrvosiRendelo.API.Services;
using OrvosiRendelo.Shared.Enums;
using OrvosiRendelo.Tests.TestHelpers;
using Xunit;

namespace OrvosiRendelo.Tests.Services;

public class ExaminationServiceTests
{
    [Theory]
    [InlineData(2, 15)]
    [InlineData(3, 18)]
    [InlineData(6, 21)]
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
            examination.Category == ExaminationCategory.General);
        Assert.Contains(result, examination =>
            examination.PatientTAJ == "987-654-321" &&
            examination.Category == ExaminationCategory.Detailed);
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


}
