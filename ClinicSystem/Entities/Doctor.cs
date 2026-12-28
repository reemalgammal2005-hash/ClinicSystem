namespace ClinicSystem.Entities
{
    public class Doctor : BaseEntity<int>
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DoctorTitle Title { get; set; }
        public int YearsOfExperience { get; set; }

        // FK
        public int ClinicId { get; set; }
        public Clinics Clinic { get; set; } = null!;
    }
}
