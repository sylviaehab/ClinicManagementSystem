using ClinicManagementSystem.Dtos.Clinics;
using ClinicManagementSystem.Dtos.Doctors;
using ClinicManagementSystem.Services.Implementation;
using ClinicManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController(IDoctorService doctorService) : ControllerBase
    {



        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct = default)
        {
            var doctors = await doctorService.GetAllDoctorsAsync(ct);
            return Ok(doctors);

        }
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await doctorService.GetDoctorByIdAsync(id, ct);
            if (doctor == null)
            {
                return NotFound();
            }
            return Ok(doctor);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto createDoctorDto, CancellationToken ct = default)
        {
            var createdDoctor = await doctorService.CreateDoctorAsync(createDoctorDto, ct);
            return Ok(createdDoctor );
        }
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<IActionResult> Update(int id, UpdateDoctorDto updateDoctorDto, CancellationToken ct = default)
        {
            var updatedDoctor = await doctorService.UpdateDoctorAsync(id, updateDoctorDto, ct);
            return updatedDoctor ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var deleteDoctor = await doctorService.DeleteDoctorAsync(id, ct);
            return deleteDoctor ? NoContent() : NotFound();
        }



    }
}
