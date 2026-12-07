
using System.ComponentModel.DataAnnotations;
using OrvosiRendelo.Shared.Enums;

namespace OrvosiRendelo.Shared.DTOs.Examinations;

public class UpdateExaminationStatusDto
{
    [Required]
    [EnumDataType(typeof(ExaminationStatus))]
    public ExaminationStatus? Status { get; set; }
}
