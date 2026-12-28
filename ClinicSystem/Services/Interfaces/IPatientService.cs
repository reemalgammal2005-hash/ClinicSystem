using ClinicSystem.DTOs;

namespace ClinicSystem.Services.Interfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default);
        Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default);
        // null => data conflicts with existing records
        Task<PatientDto?> CreateAsync(CreatePatientDto dto, CancellationToken ct = default);
        Task<ServiceResult> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default);
        Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default);
    }
}
