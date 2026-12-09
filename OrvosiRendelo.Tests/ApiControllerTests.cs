using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using OrvosiRendelo.API.Controllers;
using OrvosiRendelo.API.Services.Interfaces;
using OrvosiRendelo.Shared.DTOs.Examinations;
using OrvosiRendelo.Shared.DTOs.Patients;
using OrvosiRendelo.Shared.Enums;

namespace OrvosiRendelo.Tests;

public class ApiControllerTests
{
    [Fact]
    public async Task CreatePatient_ReturnsCreatedAtActionAndCallsService()
    {
        var patientService = Substitute.For<IPatientService>();
        var dto = new CreatePatientDto
        {
            TAJ = "123-456-789",
            Name = "Teszt Elek",
            PhoneNumber = "+36301234567",
            BirthDate = new DateTime(1995, 5, 15),
            Address = "Debrecen, Teszt utca 10."
        };
        var patient = new PatientDto
        {
            Id = 42,
            TAJ = dto.TAJ,
            Name = dto.Name,
            PhoneNumber = dto.PhoneNumber,
            BirthDate = dto.BirthDate!.Value,
            Address = dto.Address
        };

        patientService.CreateAsync(dto).Returns(Task.FromResult(patient));

        var controller = new PatientsController(patientService);

        var result = await controller.Create(dto);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(PatientsController.GetById), createdResult.ActionName);
        Assert.Equal(patient.Id, createdResult.RouteValues?["id"]);
        Assert.Same(patient, createdResult.Value);
        await patientService.Received(1).CreateAsync(dto);
    }

    [Fact]
    public async Task UpdateExaminationStatus_ReturnsNoContentAndCallsService()
    {
        var examinationService = Substitute.For<IExaminationService>();
        const int examinationId = 42;
        var dto = new UpdateExaminationStatusDto
        {
            Status = ExaminationStatus.InProgress
        };

        examinationService
            .UpdateStatusAsync(examinationId, dto)
            .Returns(Task.CompletedTask);

        var controller = new ExaminationsController(examinationService);

        var result = await controller.UpdateStatus(examinationId, dto);

        Assert.IsType<NoContentResult>(result);
        await examinationService
            .Received(1)
            .UpdateStatusAsync(examinationId, dto);
    }
}
