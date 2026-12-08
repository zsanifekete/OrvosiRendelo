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

    [HttpPost]
    [ProducesResponseType(typeof(PatientDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PatientDto>> Create(CreatePatientDto dto)
    {
        var patient = await patientService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = patient.Id },
            patient);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PatientDto>> Update(
    int id,
    UpdatePatientDto dto)
    {
        var patient = await patientService.UpdateAsync(id, dto);

        return Ok(patient);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        await patientService.DeleteAsync(id);

        return NoContent();
    }
}