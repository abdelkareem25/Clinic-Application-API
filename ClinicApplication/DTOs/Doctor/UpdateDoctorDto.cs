using ClinicApplication.Entites.Enums;
using System.ComponentModel.DataAnnotations;

namespace ClinicApplication.DTOs.Doctor
{
    public class UpdateDoctorDto
    {

        [Required, MaxLength(100)]
        public string FullName { get; set; } = null!;

        [Required, EmailAddress, MaxLength(256)]
        public string Email { get; set; } = null!;

        [Required, Phone, MaxLength(20)]
        public string Phone { get; set; } = null!;

        [Required, EnumDataType(typeof(Title))]
        public Title? Title { get; set; }

        [Range(0, 60)]
        public int YearsOfExperience { get; set; }

        [Range(1, int.MaxValue)]
        public int ClinicId { get; set; }
    }
}
