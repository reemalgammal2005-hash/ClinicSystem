using ClinicSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ClinicSystem.Context
{
    public class ClinicDbContext(DbContextOptions<ClinicDbContext>options):DbContext(options)
    {
        public DbSet<Clinics> Clinics { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
