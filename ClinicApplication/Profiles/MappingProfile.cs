using AutoMapper;
using ClinicApplication.DTOs.Clinic;
using ClinicApplication.Entites;

namespace ClinicApplication.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Clinic,ClinicDto>();
            CreateMap<CreateClinicDto,Clinic>();
            CreateMap<UpdateClinicDto,Clinic>();
        }
    }
}
