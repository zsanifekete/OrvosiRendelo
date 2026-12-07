using System.ComponentModel.DataAnnotations;

namespace OrvosiRendelo.Shared.DTOs.Patients;

public class UpdatePatientDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    public DateTime? BirthDate { get; set; }

    [Required]
    public string Address { get; set; } = string.Empty;
}