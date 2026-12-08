using OrvosiRendelo.Shared.DTOs.Examinations;

namespace OrvosiRendelo.API.Services.Interfaces;

public interface IExaminationService
{
    Task<IEnumerable<ExaminationDto>> GetAllAsync();
    Task<ExaminationDto> GetByIdAsync(int id);
    Task<ExaminationDto> CreateAsync(CreateExaminationDto dto);
    Task<ExaminationDto> UpdateAsync(int id, UpdateExaminationDto dto);
    Task DeleteAsync(int id);
    Task UpdateStatusAsync(int id, UpdateExaminationStatusDto dto);
    Task<int> GetEstimatedWaitingTimeAsync(int id);
}