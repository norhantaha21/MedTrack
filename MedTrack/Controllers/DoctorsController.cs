using MedTrack.ServicesAbstraction;
using MedTrack.Shared.Dtos.DoctorDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedTrack.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        // Create - Anonymous (تسجيل دكتور جديد)
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Create([FromBody] CreateDoctorDto dto)
        {
            var result = await _doctorService.CreateDoctorAsync(dto);
            return Ok(result);
        }

        // GetAll - Doctor + Patient
        [HttpGet]
        [Authorize(Roles = "Doctor,Patient")]
        public async Task<IActionResult> GetAll()
        {
            var doctors = await _doctorService.GermanAllDoctorsAsync();
            return Ok(doctors);
        }

        // GetById - Doctor + Patient
        [HttpGet("{id}")]
        [Authorize(Roles = "Doctor,Patient")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id);
            if (doctor == null) return NotFound(new { message = "Doctor not found." });

            return Ok(doctor);
        }

        // Delete - Doctor only
        [HttpDelete("{id}")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _doctorService.DeleteDoctorAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}