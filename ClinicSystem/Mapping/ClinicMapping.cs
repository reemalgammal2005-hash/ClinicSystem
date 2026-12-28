using ClinicSystem.DTOs;
using ClinicSystem.Entities;

namespace ClinicSystem.Mapping
{
    public static class ClinicMapping
    {
        public static ClinicDto ToDto(this Clinics clinic) => new()
        {
            Id = clinic.Id,
            Name = clinic.Name,
            Specialty = clinic.Specialty,
            Location = clinic.Location,
            Phone = clinic.Phone,
            IsActive = clinic.IsActive
        };

        public static Clinics ToEntity(this CreateClinicDto dto)
        {
            var clinic = new Clinics();
            dto.MapTo(clinic);
            return clinic;
        }

        public static void MapTo(this CreateClinicDto dto, Clinics clinic)
        {
            clinic.Name = dto.Name;
            clinic.Specialty = dto.Specialty;
            clinic.Location = dto.Location;
            clinic.Phone = dto.Phone;
            clinic.IsActive = dto.IsActive;
        }
    }
}
