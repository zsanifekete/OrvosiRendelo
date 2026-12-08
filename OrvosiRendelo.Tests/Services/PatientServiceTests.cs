
using Microsoft.EntityFrameworkCore;
using OrvosiRendelo.API.Entities;
using OrvosiRendelo.API.Exceptions;
using OrvosiRendelo.API.Services;
using OrvosiRendelo.Shared.DTOs.Patients;
using OrvosiRendelo.Tests.TestHelpers;

namespace OrvosiRendelo.Tests.Services;

public class PatientServiceTests
{
    private readonly PatientService _patientService;
    private readonly OrvosiRendelo.API.Data.ApplicationDbContext _context;

    public PatientServiceTests()
    {
        _context = TestDbContextFactory.Create();
        _patientService = new PatientService(_context);
    }


    [Fact]
    public async Task GetAllAsync_WhenNoPatientsExist_ReturnsEmptyList()
    {
        // Act
        var result = await _patientService.GetAllAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllAsync_WhenPatientsExist_ReturnsAllPatients()
    {
        // Arrange
        _context.Patients.AddRange(
            new Patient
            {
                TAJ = "123-456-789",
                Name = "Teszt Elek",
                PhoneNumber = "+36301234567",
                BirthDate = new DateTime(1995, 5, 15),
                Address = "Debrecen, Teszt utca 10."
            },
            new Patient
            {
                TAJ = "987-654-321",
                Name = "Minta János",
                PhoneNumber = "+36309876543",
                BirthDate = new DateTime(1990, 3, 20),
                Address = "Debrecen, Minta utca 5."
            });

        await _context.SaveChangesAsync();

        // Act
        var result = (await _patientService.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, patient => patient.TAJ == "123-456-789");
        Assert.Contains(result, patient => patient.TAJ == "987-654-321");
    }

    [Fact]
    public async Task GetByIdAsync_WhenPatientExists_ReturnsPatient()
    {
        // Arrange
        var patient = new Patient
        {
            TAJ = "123-456-789",
            Name = "Teszt Elek",
            PhoneNumber = "+36301234567",
            BirthDate = new DateTime(1995, 5, 15),
            Address = "Debrecen, Teszt utca 10."
        };

        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();

        // Act
        var result = await _patientService.GetByIdAsync(patient.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(patient.Id, result.Id);
        Assert.Equal(patient.TAJ, result.TAJ);
        Assert.Equal(patient.Name, result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_WhenPatientDoesNotExist_ThrowsPatientNotFoundException()
    {
        // Arrange
        const int nonExistentId = 999999;

        // Act & Assert
        await Assert.ThrowsAsync<PatientNotFoundException>(
            () => _patientService.GetByIdAsync(nonExistentId));
    }

    [Fact]
    public async Task CreateAsync_WhenPatientIsValid_CreatesPatient()
    {
        // Arrange
        var dto = new CreatePatientDto
        {
            TAJ = "123-456-789",
            Name = "Teszt Elek",
            PhoneNumber = "+36301234567",
            BirthDate = new DateTime(1995, 5, 15),
            Address = "Debrecen, Teszt utca 10."
        };

        // Act
        var result = await _patientService.CreateAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Id > 0);
        Assert.Equal(dto.TAJ, result.TAJ);
        Assert.Equal(dto.Name, result.Name);

        var savedPatient = await _context.Patients
            .FirstOrDefaultAsync(patient => patient.TAJ == dto.TAJ);

        Assert.NotNull(savedPatient);
    }

    [Fact]
    public async Task CreateAsync_WhenTAJAlreadyExists_ThrowsPatientAlreadyExistsException()
    {
        // Arrange
        var existingPatient = new Patient
        {
            TAJ = "123-456-789",
            Name = "Meglévő Beteg",
            PhoneNumber = "+36301234567",
            BirthDate = new DateTime(1990, 1, 1),
            Address = "Debrecen, Teszt utca 1."
        };

        _context.Patients.Add(existingPatient);
        await _context.SaveChangesAsync();

        var dto = new CreatePatientDto
        {
            TAJ = "123-456-789",
            Name = "Másik Beteg",
            PhoneNumber = "+36309876543",
            BirthDate = new DateTime(1995, 5, 15),
            Address = "Debrecen, Teszt utca 10."
        };

        // Act & Assert
        await Assert.ThrowsAsync<PatientAlreadyExistsException>(
            () => _patientService.CreateAsync(dto));

        Assert.Equal(1, await _context.Patients.CountAsync());
    }

    [Fact]
    public async Task UpdateAsync_WhenPatientExists_UpdatesPatient()
    {
        // Arrange
        var patient = new Patient
        {
            TAJ = "123-456-789",
            Name = "Régi Név",
            PhoneNumber = "+36301234567",
            BirthDate = new DateTime(1995, 5, 15),
            Address = "Debrecen, Régi utca 1."
        };

        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();

        var dto = new UpdatePatientDto
        {
            Name = "Új Név",
            PhoneNumber = "+36309876543",
            BirthDate = new DateTime(1996, 6, 20),
            Address = "Debrecen, Új utca 2."
        };

        // Act
        var result = await _patientService.UpdateAsync(patient.Id, dto);

        // Assert
        Assert.Equal("Új Név", result.Name);
        Assert.Equal("+36309876543", result.PhoneNumber);
        Assert.Equal(new DateTime(1996, 6, 20), result.BirthDate);
        Assert.Equal("Debrecen, Új utca 2.", result.Address);
        Assert.Equal("123-456-789", result.TAJ);
    }

    [Fact]
    public async Task UpdateAsync_WhenPatientDoesNotExist_ThrowsPatientNotFoundException()
    {
        // Arrange
        const int nonExistentId = 999999;

        var dto = new UpdatePatientDto
        {
            Name = "Új Név",
            PhoneNumber = "+36309876543",
            BirthDate = new DateTime(1996, 6, 20),
            Address = "Debrecen, Új utca 2."
        };

        // Act & Assert
        await Assert.ThrowsAsync<PatientNotFoundException>(
            () => _patientService.UpdateAsync(nonExistentId, dto));
    }

    [Fact]
    public async Task DeleteAsync_WhenPatientExistsWithoutExaminations_DeletesPatient()
    {
        // Arrange
        var patient = new Patient
        {
            TAJ = "123-456-789",
            Name = "Teszt Elek",
            PhoneNumber = "+36301234567",
            BirthDate = new DateTime(1995, 5, 15),
            Address = "Debrecen, Teszt utca 10."
        };

        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();

        // Act
        await _patientService.DeleteAsync(patient.Id);

        // Assert
        var deletedPatient = await _context.Patients
            .FirstOrDefaultAsync(p => p.Id == patient.Id);

        Assert.Null(deletedPatient);
    }

    [Fact]
    public async Task DeleteAsync_WhenPatientDoesNotExist_ThrowsPatientNotFoundException()
    {
        // Arrange
        const int nonExistentId = 999999;

        // Act & Assert
        await Assert.ThrowsAsync<PatientNotFoundException>(
            () => _patientService.DeleteAsync(nonExistentId));
    }

    [Fact]
    public async Task DeleteAsync_WhenPatientHasExaminations_ThrowsPatientHasExaminationsException()
    {
        // Arrange
        var patient = new Patient
        {
            TAJ = "123-456-789",
            Name = "Teszt Elek",
            PhoneNumber = "+36301234567",
            BirthDate = new DateTime(1995, 5, 15),
            Address = "Debrecen, Teszt utca 10."
        };

        _context.Patients.Add(patient);

        _context.Examinations.Add(new Examination
        {
            PatientTAJ = patient.TAJ,
            Category = OrvosiRendelo.Shared.Enums.ExaminationCategory.General,
            Severity = OrvosiRendelo.Shared.Enums.SeverityLevel.Mild,
            Status = OrvosiRendelo.Shared.Enums.ExaminationStatus.Registered
        });

        await _context.SaveChangesAsync();

        // Act & Assert
        await Assert.ThrowsAsync<PatientHasExaminationsException>(
            () => _patientService.DeleteAsync(patient.Id));

        Assert.NotNull(
            await _context.Patients.FirstOrDefaultAsync(p => p.Id == patient.Id));
    }
}
