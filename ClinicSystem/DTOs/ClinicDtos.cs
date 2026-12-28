using System.ComponentModel.DataAnnotations;

namespace ClinicSystem.DTOs
{
    public class ClinicDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Specialty { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public bool IsActive { get; set; }
    }

    public class CreateClinicDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = null!;
        [Required, MaxLength(100)]
        public string Specialty { get; set; } = null!;
        [Required, MaxLength(200)]
        public string Location { get; set; } = null!;
        [Required, MaxLength(20)]
        public string Phone { get; set; } = null!;
        public bool IsActive { get; set; } = true;
    }

    public class UpdateClinicDto : CreateClinicDto
    {
    }
}
