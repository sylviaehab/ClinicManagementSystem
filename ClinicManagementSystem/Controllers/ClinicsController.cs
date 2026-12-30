using ClinicManagementSystem.Dtos.Clinics;
using ClinicManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ClinicsController(IClinicService clinicService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct=default)
        {
           var clinics =await clinicService.GetAllAsync(ct);
            return Ok(clinics);

        }
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDto>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await clinicService.GetByIdAsync(id, ct);
            if (clinic == null)
            {
                return NotFound();
            }
            return Ok(clinic);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto createClinicDto, CancellationToken ct = default)
        {
            var createdClinic = await clinicService.CreateAsync(createClinicDto, ct);
            return Ok(createdClinic);
        }
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<IActionResult> Update(int id, UpdateClinicDto updateClinicDto,CancellationToken ct = default)
        {
        var updatedClinic = await clinicService.UpdateAsync(id, updateClinicDto, ct);
            return updatedClinic  ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var deleteClinic = await clinicService.DeleteAsync( id, ct);
            return deleteClinic ? NoContent() : NotFound();
        }





        [HttpPatch("{id}/status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<IActionResult> UpdateStatus(int id, UpdateClinicStatusDto updateClinicStatusDto,CancellationToken ct = default)
        {
            var result = await clinicService.ChangeStatusAsync(id, updateClinicStatusDto, ct);
            return result ? NoContent() : NotFound();
        }

    }
}
