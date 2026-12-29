using AutoMapper;
using ClinicApplication.DTOs.Clinic;
using ClinicApplication.DTOs.Doctor;
using ClinicApplication.DTOs.Patients;
using ClinicApplication.Entites;

namespace ClinicApplication.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapClinic();
            MapPatient();
            MapDoctor();
        }
        private void MapClinic()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
        }
        private void MapPatient()
        {
            CreateMap<Patient, PatientDto>();
            CreateMap<CreatePatientDto, Patient>();
            CreateMap<UpdatePatientDto, Patient>();
        }
        private void MapDoctor()
        {
            CreateMap<Doctor,DoctorDto>();
            CreateMap<CreateDoctorDto,Doctor>();
            CreateMap<UpdateDoctorDto,Doctor>();
        }
    }
}
