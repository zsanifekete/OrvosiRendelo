
using Microsoft.AspNetCore.Mvc;
using OrvosiRendelo.API.Services.Interfaces;
using OrvosiRendelo.Shared.DTOs.Examinations;

namespace OrvosiRendelo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExaminationsController(
    IExaminationService examinationService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExaminationDto>>> GetAll()
    {
        var examinations = await examinationService.GetAllAsync();

        return Ok(examinations);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ExaminationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExaminationDto>> GetById(int id)
    {
        var examination = await examinationService.GetByIdAsync(id);

        return Ok(examination);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ExaminationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExaminationDto>> Create(CreateExaminationDto dto)
    {
        var examination = await examinationService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = examination.Id },
            examination);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ExaminationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ExaminationDto>> Update(
        int id,
        UpdateExaminationDto dto)
    {
        var examination = await examinationService.UpdateAsync(id, dto);

        return Ok(examination);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        await examinationService.DeleteAsync(id);

        return NoContent();
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateStatus(
        int id,
        UpdateExaminationStatusDto dto)
    {
        await examinationService.UpdateStatusAsync(id, dto);

        return NoContent();
    }


    [HttpGet("{id:int}/waiting-time")]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<int>> GetEstimatedWaitingTime(int id)
    {
        var waitingTime = await examinationService
            .GetEstimatedWaitingTimeAsync(id);

        return Ok(waitingTime);
    }

}
