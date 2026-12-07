using OrvosiRendelo.Shared.Enums;

namespace OrvosiRendelo.Shared.DTOs.Examinations;

public class ExaminationDto
{
    public int Id { get; set; }

    public string PatientTAJ { get; set; } = string.Empty;

    public ExaminationCategory Category { get; set; }

    public SeverityLevel Severity { get; set; }

    public string? Report { get; set; }

    public ExaminationStatus Status { get; set; }

    public string? PrescribedMedications { get; set; }

    public double EstimatedWaitingTime { get; set; }
}