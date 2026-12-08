
using Microsoft.EntityFrameworkCore;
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

}
