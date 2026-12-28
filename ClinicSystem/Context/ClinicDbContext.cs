using ClinicSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ClinicSystem.Context
{
    public class ClinicDbContext(DbContextOptions<ClinicDbContext>options):DbContext(options)
    {
        public DbSet<Clinics> Clinics { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
