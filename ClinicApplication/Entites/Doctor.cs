using ClinicApplication.Entites.Enums;

namespace ClinicApplication.Entites
{
    public class Doctor : BaseEntity
    {
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public Title Title { get; set; } = default!;
        public DateTime YearsOfExperience { get; set; } = default!;

        public int ClinicId { get; set; }  // FK
        public Clinic Clinic { get; set; } = null!;
    }

}
