using ClinicSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSystem.Configuration
{
    public class ClinicConfiguration : IEntityTypeConfiguration<Clinics>
    {
        public void Configure(EntityTypeBuilder<Clinics> builder)
        {
            builder.Property(C => C.Name).IsRequired().HasMaxLength(100);
            builder.HasIndex(C => C.Name).IsUnique();
            builder.Property(C => C.Specialty).IsRequired().HasMaxLength(100);
            builder.Property(C => C.Phone).IsRequired().HasMaxLength(20);
            builder.Property(C => C.Location).IsRequired().HasMaxLength(200);
        }
    }
}
