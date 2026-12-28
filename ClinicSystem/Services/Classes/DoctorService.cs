using ClinicSystem.DTOs;
using ClinicSystem.Entities;
using ClinicSystem.Mapping;
using ClinicSystem.Repositories.Interfaces;
using ClinicSystem.Services.Interfaces;

namespace ClinicSystem.Services.Classes
{
    public class DoctorService(
        IDoctorRepository repository,
        IGenericRepository<Clinics, int> clinics) : IDoctorService
    {
        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            return (await repository.GetAllWithClinicAsync(ct)).Select(D => D.ToDto());
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return (await repository.GetByIdWithClinicAsync(id, ct))?.ToDto();
        }

        public async Task<DoctorDto?> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            if (await HasConflictAsync(dto, 0, ct))
                return null;

            var doctor = dto.ToEntity();
            if (await repository.AddAsync(doctor, ct) == 0)
                return null;

            return await GetByIdAsync(doctor.Id, ct);
        }

        public async Task<ServiceResult> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await repository.GetByIdAsync(id, ct);
            if (doctor is null)
                return ServiceResult.NotFound;

            if (await HasConflictAsync(dto, id, ct))
                return ServiceResult.Conflict;

            dto.MapTo(doctor);
            return await repository.UpdateAsync(doctor, ct) > 0 ? ServiceResult.Success : ServiceResult.Conflict;
        }

        public async Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await repository.GetByIdAsync(id, ct);
            if (doctor is null)
                return ServiceResult.NotFound;

            return await repository.DeleteAsync(doctor, ct) > 0 ? ServiceResult.Success : ServiceResult.Conflict;
        }

        // Email and phone are unique, and the clinic must exist
        private async Task<bool> HasConflictAsync(CreateDoctorDto dto, int id, CancellationToken ct)
        {
            return !await clinics.AnyAsync(C => C.Id == dto.ClinicId, ct)
                || await repository.AnyAsync(D => D.Id != id && (D.Email == dto.Email || D.Phone == dto.Phone), ct);
        }
    }
}
