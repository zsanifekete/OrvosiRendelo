using System.ComponentModel.DataAnnotations;
using OrvosiRendelo.Shared.Enums;

namespace OrvosiRendelo.Shared.DTOs.Examinations;

public class UpdateExaminationStatusDto
{
    [Required]
    public ExaminationStatus? Status { get; set; }
}