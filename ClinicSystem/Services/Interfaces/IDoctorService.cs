using ClinicSystem.DTOs;

namespace ClinicSystem.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default);
        Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default);
        // null => data conflicts with existing records
        Task<DoctorDto?> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default);
        Task<ServiceResult> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default);
        Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default);
    }
}
