using ClinicSystem.DTOs;
using ClinicSystem.Entities;

namespace ClinicSystem.Mapping
{
    public static class PatientMapping
    {
        public static PatientDto ToDto(this Patient patient) => new()
        {
            Id = patient.Id,
            FullName = patient.FullName,
            Phone = patient.Phone,
            Email = patient.Email,
            DateOfBirth = patient.DateOfBirth,
            Gender = patient.Gender.ToString()
        };

        public static Patient ToEntity(this CreatePatientDto dto)
        {
            var patient = new Patient();
            dto.MapTo(patient);
            return patient;
        }

        public static void MapTo(this CreatePatientDto dto, Patient patient)
        {
            patient.FullName = dto.FullName;
            patient.Phone = dto.Phone;
            patient.Email = dto.Email;
            patient.DateOfBirth = dto.DateOfBirth!.Value;
            patient.Gender = dto.Gender!.Value;
        }
    }
}
