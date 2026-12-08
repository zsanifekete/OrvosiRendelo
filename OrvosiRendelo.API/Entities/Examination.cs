
using OrvosiRendelo.Shared.Enums;

namespace OrvosiRendelo.API.Entities;

public class Examination
{
    public int Id { get; set; }

    public string PatientTAJ { get; set; } = string.Empty;

    public ExaminationCategory Category { get; set; }

    public SeverityLevel Severity { get; set; }

    public string? Report { get; set; }

    public ExaminationStatus Status { get; set; } = ExaminationStatus.Registered;

    public string? PrescribedMedications { get; set; }

    public Patient Patient { get; set; } = null!;
}
