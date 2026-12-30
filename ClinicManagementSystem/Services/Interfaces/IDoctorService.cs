using ClinicManagementSystem.Dtos.Doctors;

namespace ClinicManagementSystem.Services.Interfaces
{
    public interface IDoctorService
    {
     Task<ICollection<DoctorDto>> GetAllDoctorsAsync(CancellationToken ct=default);
        Task<DoctorDto> CreateDoctorAsync(CreateDoctorDto doctorDto, CancellationToken ct = default);
        Task<DoctorDto> GetDoctorByIdAsync(int doctorId, CancellationToken ct = default);
        Task<bool> UpdateDoctorAsync(int doctorId, UpdateDoctorDto doctorDto, CancellationToken ct = default);
        Task<bool> DeleteDoctorAsync(int doctorId, CancellationToken ct = default);

    }
}
