using ClinicApplication.Entites.Enums;

namespace ClinicApplication.DTOs.Patients
{
    public class CreatePatientDto
    {
        public string FullName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? Email { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
    }
}
