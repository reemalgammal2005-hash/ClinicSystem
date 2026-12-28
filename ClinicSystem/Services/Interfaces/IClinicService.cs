using ClinicSystem.DTOs;

namespace ClinicSystem.Services.Interfaces
{
    public interface IClinicService
    {
        Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default);
        Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default);
        // null => data conflicts with existing records
        Task<ClinicDto?> CreateAsync(CreateClinicDto dto, CancellationToken ct = default);
        Task<ServiceResult> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default);
        Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default);
    }
}
