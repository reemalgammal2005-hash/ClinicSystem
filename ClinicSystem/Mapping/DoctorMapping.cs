using ClinicSystem.DTOs;
using ClinicSystem.Entities;

namespace ClinicSystem.Mapping
{
    public static class DoctorMapping
    {
        public static DoctorDto ToDto(this Doctor doctor) => new()
        {
            Id = doctor.Id,
            FullName = doctor.FullName,
            Email = doctor.Email,
            Phone = doctor.Phone,
            Title = doctor.Title.ToString(),
            YearsOfExperience = doctor.YearsOfExperience,
            ClinicId = doctor.ClinicId,
            ClinicName = doctor.Clinic?.Name ?? string.Empty
        };

        public static Doctor ToEntity(this CreateDoctorDto dto)
        {
            var doctor = new Doctor();
            dto.MapTo(doctor);
            return doctor;
        }

        public static void MapTo(this CreateDoctorDto dto, Doctor doctor)
        {
            doctor.FullName = dto.FullName;
            doctor.Email = dto.Email;
            doctor.Phone = dto.Phone;
            doctor.Title = dto.Title!.Value;
            doctor.YearsOfExperience = dto.YearsOfExperience;
            doctor.ClinicId = dto.ClinicId;
        }
    }
}
