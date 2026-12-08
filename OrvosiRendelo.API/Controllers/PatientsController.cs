using Microsoft.AspNetCore.Mvc;
using OrvosiRendelo.API.Services.Interfaces;
using OrvosiRendelo.Shared.DTOs.Patients;

namespace OrvosiRendelo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController(IPatientService patientService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PatientDto>>> GetAll()
    {
        var patients = await patientService.GetAllAsync();

        return Ok(patients);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PatientDto>> GetById(int id)
    {
        var patient = await patientService.GetByIdAsync(id);

        return Ok(patient);
    }
}