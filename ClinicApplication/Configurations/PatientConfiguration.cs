using ClinicApplication.Entites;
using ClinicApplication.Entites.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ClinicApplication.Configurations
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> b)
        {
            b.Property(p => p.FullName).IsRequired().HasMaxLength(100);
            b.Property(p => p.Phone).IsRequired().HasMaxLength(20);
            b.HasIndex(p => p.Phone).IsUnique();
            b.Property(p => p.Email).HasMaxLength(100);
            b.Property(p => p.DateOfBirth).IsRequired().HasColumnType("date");
            b.Property(p => p.Gender).IsRequired().HasConversion<string>().HasMaxLength(10);
                    
        }
    }
}
