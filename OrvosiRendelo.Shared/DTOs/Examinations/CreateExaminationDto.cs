using System.ComponentModel.DataAnnotations;
using OrvosiRendelo.Shared.Enums;

namespace OrvosiRendelo.Shared.DTOs.Examinations;

public class CreateExaminationDto
{
    [Required]
    [RegularExpression(@"^\d{3}-\d{3}-\d{3}$")]
    public string PatientTAJ { get; set; } = string.Empty;

    [Required]
    public ExaminationCategory? Category { get; set; }

    [Required]
    public SeverityLevel? Severity { get; set; }

    public string? Report { get; set; }

    public string? PrescribedMedications { get; set; }
}