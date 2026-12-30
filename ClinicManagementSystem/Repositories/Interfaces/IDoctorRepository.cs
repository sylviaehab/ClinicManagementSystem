using ClinicManagementSystem.Entities;

namespace ClinicManagementSystem.Repositories.Interfaces
{
    public interface IDoctorRepository : IGenaricRepository<Doctor, int>
    {
        Task<IEnumerable<Doctor>> GetAllWithClinicsAsync(CancellationToken ct);
        Task<Doctor?> GetByIdWithClinicsAsync(int id, CancellationToken ct);
    }
}
