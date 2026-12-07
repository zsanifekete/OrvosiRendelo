
using System.ComponentModel.DataAnnotations;
using OrvosiRendelo.Shared.Enums;
using OrvosiRendelo.Shared.Validation;

namespace OrvosiRendelo.Shared.DTOs.Examinations;

public class CreateExaminationDto
{
    [Required]
    [RegularExpression(@"^\d{3}-\d{3}-\d{3}$")]
    public string PatientTAJ { get; set; } = string.Empty;

    [Required]
    [EnumDataType(typeof(ExaminationCategory))]
    public ExaminationCategory? Category { get; set; }

    [Required]
    [EnumDataType(typeof(SeverityLevel))]
    public SeverityLevel? Severity { get; set; }

    [NotWhitespace]
    public string? Report { get; set; }

    public string? PrescribedMedications { get; set; }
}
