using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Repositories.Implementation
{
    public class DoctorRepository : GenaricRepository<Doctor, int>, IDoctorRepository
    {
        private readonly ClinicDbContext _dbContext;
        public DoctorRepository(ClinicDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Doctor>> GetAllWithClinicsAsync(CancellationToken ct)
        {
            return await _dbContext.Doctors
                .Include(d => d.Clinic)
                .AsNoTracking()
                .ToListAsync(ct);
        }
        public async Task<Doctor?> GetByIdWithClinicsAsync(int id, CancellationToken ct)
        {
            return await _dbContext.Doctors
                .Include(d => d.Clinic)
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id, ct);
        }
    }
}
