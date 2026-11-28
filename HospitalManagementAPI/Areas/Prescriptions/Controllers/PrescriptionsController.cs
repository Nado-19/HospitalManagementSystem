using Microsoft.AspNetCore.Authorization;
using HospitalManagementAPI.DTOs.Prescriptions;
using HospitalManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementAPI.Areas.Prescriptions.Controllers
{
    [Area("Prescriptions")]
    [Route("api/[area]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class PrescriptionsController : ControllerBase
    {
        private readonly IPrescriptionService _service;

        public PrescriptionsController(
            IPrescriptionService service)
        {
            _service = service;
        }

        // GET: api/Prescriptions
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] PrescriptionQuery query)
        {
            var result = await _service.GetAllAsync(query);

            if (query.Page.HasValue ||
                query.PageSize.HasValue)
            {
                return Ok(result);
            }

            return Ok(result.Items);
        }

        // GET: api/Prescriptions/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var prescription =
                await _service.GetByIdAsync(id);

            if (prescription == null)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Prescription not found",
                    detail: $"Prescription with ID {id} was not found.");
            }

            return Ok(prescription);
        }

        // POST: api/Prescriptions
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreatePrescriptionDto dto)
        {
            try
            {
                var prescription =
                    await _service.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = prescription.Id },
                    prescription);
            }
            catch (ArgumentException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid prescription",
                    detail: ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Prescription conflict",
                    detail: ex.Message);
            }
        }

        // PUT: api/Prescriptions/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdatePrescriptionDto dto)
        {
            try
            {
                var prescription =
                    await _service.UpdateAsync(id, dto);

                if (prescription == null)
                {
                    return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Prescription not found",
                        detail: $"Prescription with ID {id} was not found.");
                }

                return Ok(prescription);
            }
            catch (ArgumentException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid prescription",
                    detail: ex.Message);
            }
        }

        // DELETE: api/Prescriptions/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted =
                await _service.DeleteAsync(id);

            if (!deleted)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Prescription not found",
                    detail: $"Prescription with ID {id} was not found.");
            }

            return NoContent();
        }
    }
}