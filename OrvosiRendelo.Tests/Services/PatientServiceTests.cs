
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
}
