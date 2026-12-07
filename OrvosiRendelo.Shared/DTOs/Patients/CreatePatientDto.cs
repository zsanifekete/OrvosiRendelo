
using System.ComponentModel.DataAnnotations;
using OrvosiRendelo.Shared.Validation;

namespace OrvosiRendelo.Shared.DTOs.Patients;

public class CreatePatientDto
{
    [Required]
    [RegularExpression(@"^\d{3}-\d{3}-\d{3}$")]
    public string TAJ { get; set; } = string.Empty;

    [Required]
    [NotWhitespace]
    public string Name { get; set; } = string.Empty;

    [Required]
    [NotWhitespace]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [NotFutureDate]
    public DateTime? BirthDate { get; set; }

    [Required]
    [NotWhitespace]
    public string Address { get; set; } = string.Empty;
}
