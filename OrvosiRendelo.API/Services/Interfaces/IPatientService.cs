using OrvosiRendelo.Shared.DTOs.Patients;

namespace OrvosiRendelo.API.Services.Interfaces;

public interface IPatientService
{
    Task<IEnumerable<PatientDto>> GetAllAsync();

    Task<PatientDto> GetByIdAsync(int id);

    Task<PatientDto> CreateAsync(CreatePatientDto dto);

    Task<PatientDto> UpdateAsync(int id, UpdatePatientDto dto);

    Task DeleteAsync(int id);
}