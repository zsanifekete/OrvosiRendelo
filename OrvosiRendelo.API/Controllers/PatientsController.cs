using Microsoft.AspNetCore.Mvc;
using OrvosiRendelo.API.Services.Interfaces;

namespace OrvosiRendelo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController(IPatientService patientService) : ControllerBase
{
}