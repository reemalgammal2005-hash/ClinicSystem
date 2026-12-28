using ClinicSystem.DTOs;
using ClinicSystem.Services;
using ClinicSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSystem.Controllers
{
    [ApiController]
    [Route("api/clinics")]
    public class ClinicsController(IClinicService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct)
        {
            return Ok(await service.GetAllAsync(ct));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct)
        {
            var clinic = await service.GetByIdAsync(id, ct);
            return clinic is null ? NotFound() : Ok(clinic);
        }

        [HttpPost]
        public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto dto, CancellationToken ct)
        {
            var clinic = await service.CreateAsync(dto, ct);
            if (clinic is null)
                return Conflict();

            return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateClinicDto dto, CancellationToken ct)
        {
            return ToActionResult(await service.UpdateAsync(id, dto, ct));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            return ToActionResult(await service.DeleteAsync(id, ct));
        }

        private IActionResult ToActionResult(ServiceResult result) => result switch
        {
            ServiceResult.Success => NoContent(),
            ServiceResult.NotFound => NotFound(),
            _ => Conflict()
        };
    }
}
