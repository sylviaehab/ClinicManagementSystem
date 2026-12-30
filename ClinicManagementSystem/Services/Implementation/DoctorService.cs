using AutoMapper;
using ClinicManagementSystem.Dtos.Doctors;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Implementation;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Interfaces;

namespace ClinicManagementSystem.Services.Implementation
{
    public class DoctorService(IDoctorRepository doctorRepository,IMapper mapper) : IDoctorService
    {
        public async Task<DoctorDto> CreateDoctorAsync(CreateDoctorDto doctorDto, CancellationToken ct = default)
        {
           var doctor = mapper.Map<Doctor>(doctorDto);
            await doctorRepository.AddAsync(doctor, ct);
           
            return mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> DeleteDoctorAsync(int doctorId, CancellationToken ct = default)
        {
            var doctor = await doctorRepository.GetByIdWithClinicsAsync(doctorId, ct);
            if (doctor is null) return false;
            return await doctorRepository.DeleteAsync(doctor, ct)>0;
        }

        public async Task<ICollection<DoctorDto>> GetAllDoctorsAsync(CancellationToken ct = default)
        {
           var doctors=await doctorRepository.GetAllWithClinicsAsync(ct);
           return mapper.Map<ICollection<DoctorDto>>(doctors);
            
        }

        public async Task<DoctorDto> GetDoctorByIdAsync(int doctorId, CancellationToken ct = default)
        {
           var doctor = await doctorRepository.GetByIdWithClinicsAsync(doctorId, ct);
            return mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateDoctorAsync(int doctorId, UpdateDoctorDto doctorDto, CancellationToken ct = default)
        {
            var doctor = await doctorRepository.GetByIdWithClinicsAsync(doctorId, ct);
            if (doctor is null) return false;
            mapper.Map(doctorDto, doctor);
            return await doctorRepository.UpdateAsync(doctor, ct) > 0;
        }
    }
}
