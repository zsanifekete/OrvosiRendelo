namespace OrvosiRendelo.Shared.DTOs.Patients;

public class PatientDto
{
    public int Id { get; set; }

    public string TAJ { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public DateTime BirthDate { get; set; }

    public string Address { get; set; } = string.Empty;
}