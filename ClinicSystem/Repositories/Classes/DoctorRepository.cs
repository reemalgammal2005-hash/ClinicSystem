using ClinicSystem.Context;
using ClinicSystem.Entities;
using ClinicSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem.Repositories.Classes
{
    public class DoctorRepository : GenericRepository<Doctor, int>, IDoctorRepository
    {
        private readonly ClinicDbContext _context;

        public DoctorRepository(ClinicDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
        {
            return await _context.Doctors.AsNoTracking().Include(D => D.Clinic).ToListAsync(ct);
        }

        public async Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
        {
            return await _context.Doctors.AsNoTracking().Include(D => D.Clinic).FirstOrDefaultAsync(D => D.Id == id, ct);
        }
    }
}
