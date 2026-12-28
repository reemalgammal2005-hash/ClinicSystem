using ClinicSystem.Entities;

namespace ClinicSystem.Repositories.Interfaces
{
    public interface IDoctorRepository : IGenericRepository<Doctor, int>
    {
        Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default);
        Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default);
    }
}
