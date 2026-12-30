using ClinicManagementSystem.Dtos.Clinics;
using ClinicManagementSystem.Entities;

namespace ClinicManagementSystem.Services.Interfaces
{
    public interface IClinicService
    {
        public Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct);
        public Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct);
        public Task<ClinicDto?> CreateAsync(CreateClinicDto createClinic , CancellationToken ct);
        public Task<bool> UpdateAsync(int id, UpdateClinicDto updateClinic, CancellationToken ct);
        public Task<bool> DeleteAsync(int id, CancellationToken ct);
        public Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto updateClinicStatus, CancellationToken ct);
    }
}
