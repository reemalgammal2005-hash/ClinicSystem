using ClinicSystem.DTOs;
using ClinicSystem.Entities;
using ClinicSystem.Mapping;
using ClinicSystem.Repositories.Interfaces;
using ClinicSystem.Services.Interfaces;

namespace ClinicSystem.Services.Classes
{
    public class PatientService(
        IGenericRepository<Patient, int> repository) : IPatientService
    {
        public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default)
        {
            return (await repository.GetAllAsync(ct)).Select(X => X.ToDto());
        }

        public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return (await repository.GetByIdAsync(id, ct))?.ToDto();
        }

        public async Task<PatientDto?> CreateAsync(CreatePatientDto dto, CancellationToken ct = default)
        {
            if (await HasConflictAsync(dto, 0, ct))
                return null;

            var patient = dto.ToEntity();
            if (await repository.AddAsync(patient, ct) == 0)
                return null;

            return patient.ToDto();
        }

        public async Task<ServiceResult> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default)
        {
            var patient = await repository.GetByIdAsync(id, ct);
            if (patient is null)
                return ServiceResult.NotFound;

            if (await HasConflictAsync(dto, id, ct))
                return ServiceResult.Conflict;

            dto.MapTo(patient);
            return await repository.UpdateAsync(patient, ct) > 0 ? ServiceResult.Success : ServiceResult.Conflict;
        }

        public async Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default)
        {
            var patient = await repository.GetByIdAsync(id, ct);
            if (patient is null)
                return ServiceResult.NotFound;

            return await repository.DeleteAsync(patient, ct) > 0 ? ServiceResult.Success : ServiceResult.Conflict;
        }

        // Phone is unique
        private Task<bool> HasConflictAsync(CreatePatientDto dto, int id, CancellationToken ct)
        {
            return repository.AnyAsync(X => X.Id != id && X.Phone == dto.Phone, ct);
        }
    }
}
