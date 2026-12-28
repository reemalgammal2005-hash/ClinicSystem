using ClinicSystem.Entities;
using System.ComponentModel.DataAnnotations;

namespace ClinicSystem.DTOs
{
    public class PatientDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? Email { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Gender { get; set; } = null!;
    }

    public class CreatePatientDto
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = null!;
        [Required, MaxLength(20)]
        public string Phone { get; set; } = null!;
        [EmailAddress, MaxLength(100)]
        public string? Email { get; set; }
        [Required]
        public DateOnly? DateOfBirth { get; set; }
        [Required, EnumDataType(typeof(Gender))]
        public Gender? Gender { get; set; }
    }

    public class UpdatePatientDto : CreatePatientDto
    {
    }
}
