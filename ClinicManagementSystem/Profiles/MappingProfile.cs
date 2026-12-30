using AutoMapper;
using ClinicManagementSystem.Dtos.Clinics;
using ClinicManagementSystem.Dtos.Doctors;
using ClinicManagementSystem.Entities;

namespace ClinicManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();   
            CreateMap<Clinic, UpdateClinicStatusDto>();



            CreateMap<Doctor, DoctorDto>()
                .ForMember(dest => dest.ClinicName, 
                opt => opt.MapFrom(src => src.Clinic != null ? src.Clinic.Name : null));

            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
        }
    }
}
