using ClinicSystem.DTOs;
using ClinicSystem.Services;
using ClinicSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSystem.Controllers
{
    [ApiController]
    [Route("api/patients")]
    public class PatientsController(IPatientService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PatientDto>>> GetAll(CancellationToken ct)
        {
            return Ok(await service.GetAllAsync(ct));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PatientDto>> GetById(int id, CancellationToken ct)
        {
            var patient = await service.GetByIdAsync(id, ct);
            return patient is null ? NotFound() : Ok(patient);
        }

        [HttpPost]
        public async Task<ActionResult<PatientDto>> Create(CreatePatientDto dto, CancellationToken ct)
        {
            var patient = await service.CreateAsync(dto, ct);
            if (patient is null)
                return Conflict();

            return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdatePatientDto dto, CancellationToken ct)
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
