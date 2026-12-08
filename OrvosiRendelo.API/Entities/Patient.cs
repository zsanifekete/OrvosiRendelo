
namespace OrvosiRendelo.API.Entities;

public class Patient
{
    public int Id { get; set; }

    public string TAJ { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public DateTime BirthDate { get; set; }

    public string Address { get; set; } = string.Empty;

    public ICollection<Examination> Examinations { get; set; } = new List<Examination>();
}
