using ClinicSystem.Entities;
using System.ComponentModel.DataAnnotations;

namespace ClinicSystem.DTOs
{
    public class DoctorDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Title { get; set; } = null!;
        public int YearsOfExperience { get; set; }
        public int ClinicId { get; set; }
        public string ClinicName { get; set; } = null!;
    }

    public class CreateDoctorDto
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = null!;
        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = null!;
        [Required, MaxLength(20)]
        public string Phone { get; set; } = null!;
        [Required, EnumDataType(typeof(DoctorTitle))]
        public DoctorTitle? Title { get; set; }
        [Range(0, 60)]
        public int YearsOfExperience { get; set; }
        [Range(1, int.MaxValue)]
        public int ClinicId { get; set; }
    }

    public class UpdateDoctorDto : CreateDoctorDto
    {
    }
}
