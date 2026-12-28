using ClinicSystem.DTOs;
using ClinicSystem.Services;
using ClinicSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSystem.Controllers
{
    [ApiController]
    [Route("api/doctors")]
    public class DoctorsController(IDoctorService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct)
        {
            return Ok(await service.GetAllAsync(ct));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<DoctorDto>> GetById(int id, CancellationToken ct)
        {
            var doctor = await service.GetByIdAsync(id, ct);
            return doctor is null ? NotFound() : Ok(doctor);
        }

        [HttpPost]
        public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto, CancellationToken ct)
        {
            var doctor = await service.CreateAsync(dto, ct);
            if (doctor is null)
                return Conflict();

            return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateDoctorDto dto, CancellationToken ct)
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
