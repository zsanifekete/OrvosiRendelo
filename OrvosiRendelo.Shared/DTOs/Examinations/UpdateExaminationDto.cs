using System.ComponentModel.DataAnnotations;
using OrvosiRendelo.Shared.Enums;

namespace OrvosiRendelo.Shared.DTOs.Examinations;

public class UpdateExaminationDto
{
    [Required]
    public ExaminationCategory? Category { get; set; }

    [Required]
    public SeverityLevel? Severity { get; set; }

    public string? Report { get; set; }

    public string? PrescribedMedications { get; set; }
}