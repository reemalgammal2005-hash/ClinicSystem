using ClinicSystem.DTOs;
using ClinicSystem.Entities;
using ClinicSystem.Mapping;
using ClinicSystem.Repositories.Interfaces;
using ClinicSystem.Services.Interfaces;

namespace ClinicSystem.Services.Classes
{
    public class ClinicService(
        IGenericRepository<Clinics, int> repository,
        IGenericRepository<Doctor, int> doctors) : IClinicService
    {
        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
            return (await repository.GetAllAsync(ct)).Select(X => X.ToDto());
        }

        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return (await repository.GetByIdAsync(id, ct))?.ToDto();
        }

        public async Task<ClinicDto?> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
        {
            if (await HasConflictAsync(dto, 0, ct))
                return null;

            var clinic = dto.ToEntity();
            if (await repository.AddAsync(clinic, ct) == 0)
                return null;

            return clinic.ToDto();
        }

        public async Task<ServiceResult> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = await repository.GetByIdAsync(id, ct);
            if (clinic is null)
                return ServiceResult.NotFound;

            if (await HasConflictAsync(dto, id, ct))
                return ServiceResult.Conflict;

            dto.MapTo(clinic);
            return await repository.UpdateAsync(clinic, ct) > 0 ? ServiceResult.Success : ServiceResult.Conflict;
        }

        public async Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await repository.GetByIdAsync(id, ct);
            if (clinic is null)
                return ServiceResult.NotFound;

            // Restrict: a clinic that still has doctors cannot be deleted
            if (await doctors.AnyAsync(D => D.ClinicId == id, ct))
                return ServiceResult.Conflict;

            return await repository.DeleteAsync(clinic, ct) > 0 ? ServiceResult.Success : ServiceResult.Conflict;
        }

        // Name is unique
        private Task<bool> HasConflictAsync(CreateClinicDto dto, int id, CancellationToken ct)
        {
            return repository.AnyAsync(X => X.Id != id && X.Name == dto.Name, ct);
        }
    }
}
