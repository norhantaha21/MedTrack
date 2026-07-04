using MedTrack.ServicesAbstraction;
using MedTrack.Shared.Dtos.LabTestsDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedTrack.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LabTestsController : ControllerBase
    {
        private readonly ILabTestService _labTestService;

        public LabTestsController(ILabTestService labTestService)
        {
            _labTestService = labTestService;
        }

        // Doctor بيطلب التحليل
        [HttpPost]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> CreateRequest([FromBody] CreateLabTestDto dto)
        {
            var result = await _labTestService.CreateLabTestRequestAsync(dto);
            if (result == null) return NotFound(new { message = "Patient is not registered in the system." });

            return Ok(result);
        }

        // Laboratory بيرفع النتيجة
        [HttpPut("{id}/result")]
        [Authorize(Roles = "Laboratory")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateResult(Guid id, IFormFile file, string? additionalNotes)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Please upload a valid file." });

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            var dto = new UpdateLabTestResultDto
            {
                ResultFilePath = $"/uploads/{uniqueFileName}",
                AdditionalNotes = additionalNotes
            };

            var result = await _labTestService.UpdateLabTestResultAsync(id, dto);
            if (!result) return NotFound(new { message = "Lab test not found." });

            return Ok(new { message = "Result file uploaded and saved successfully.", filePath = dto.ResultFilePath });
        }

        // Doctor + Patient بيشوفوا نتايج المريض
        [HttpGet("patient/{nationalId}")]
        [Authorize(Roles = "Doctor,Patient")]
        public async Task<IActionResult> GetPatientTests(string nationalId)
        {
            var tests = await _labTestService.GetPatientLabTestsAsync(nationalId);
            return Ok(tests);
        }

        // Laboratory بيشوف الطلبات المعلقة
        [HttpGet("pending")]
        [Authorize(Roles = "Doctor,Laboratory")]
        public async Task<IActionResult> GetPendingTests()
        {
            var tests = await _labTestService.GetPendingLabTestsAsync();
            return Ok(tests);
        }

        // Doctor بيحذف الطلب
        [HttpDelete("{id}")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _labTestService.DeleteLabTestAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}