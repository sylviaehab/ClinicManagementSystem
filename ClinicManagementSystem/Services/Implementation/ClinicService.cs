using AutoMapper;
using ClinicManagementSystem.Dtos.Clinics;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Interfaces;

namespace ClinicManagementSystem.Services.Implementation
{
    public class ClinicService(IGenaricRepository<Clinic, int> clinicRepository,IMapper mapper ) : IClinicService
    {
        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto updateClinicStatus, CancellationToken ct)
        {
            var clinic = await clinicRepository.GetByIdAsync(id, ct);
            if (clinic == null)
            {
                return false;
            }
            clinic.IsActive = updateClinicStatus.IsActive;
            return await clinicRepository.UpdateAsync(clinic, ct) > 0;
        }

        public async Task<ClinicDto?> CreateAsync(CreateClinicDto createClinic, CancellationToken ct)
        {
            var clinic = mapper.Map<Clinic>(createClinic);
          await  clinicRepository.AddAsync(clinic, ct);
            return mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            var clinic = await clinicRepository.GetByIdAsync(id, ct);
            if (clinic == null)
            {
                return false;
            }
            return await clinicRepository.DeleteAsync(clinic, ct) > 0;
        }

        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct)
        {
            var clinics = await clinicRepository.GetAllAsync(ct);
           
            return mapper.Map<IEnumerable<ClinicDto>>(clinics); 
        }

        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct)
        {
            var clinic = await clinicRepository.GetByIdAsync(id, ct);
            return mapper.Map<ClinicDto?>(clinic);
        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDto updateClinic, CancellationToken ct)
        {
           //var clinic=mapper.Map<Clinic>(updateClinic);
          var clinic = await clinicRepository.GetByIdAsync(id, ct);
            if(clinic == null)
            {
                return false;
            }
            mapper.Map(updateClinic, clinic);
            return await clinicRepository.UpdateAsync(clinic,ct)>0;
        }
    }
}
