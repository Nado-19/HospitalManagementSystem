using Microsoft.AspNetCore.Authorization;
using HospitalManagementAPI.DTOs.Doctors;
using HospitalManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementAPI.Areas.Doctors.Controllers
{
    [Area("Doctors")]
    [Route("api/[area]")]
    [ApiController]
    [Authorize(Roles = "Admin,Receptionist")]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        // GET: api/Doctors
        [HttpGet]
        public async Task<IActionResult> GetDoctors(
            [FromQuery] DoctorQuery query)
        {
            var result = await _doctorService
                .GetAllAsync(query);

            // Preserve compatibility with existing UI
            if (!query.Page.HasValue &&
                !query.PageSize.HasValue)
            {
                return Ok(result.Items);
            }

            return Ok(result);
        }

        // GET: api/Doctors/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetDoctor(int id)
        {
            var doctor = await _doctorService
                .GetByIdAsync(id);

            if (doctor == null)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Doctor not found",
                    detail: "The requested doctor does not exist.");
            }

            return Ok(doctor);
        }

        // POST: api/Doctors
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateDoctor(
            [FromBody] CreateDoctorDto dto)
        {
            try
            {
                var doctor = await _doctorService
                    .CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetDoctor),
                    new { id = doctor.Id },
                    doctor);
            }
            catch (ArgumentException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid doctor data",
                    detail: ex.Message);
            }
        }

        // PUT: api/Doctors/5
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateDoctor(
            int id,
            [FromBody] UpdateDoctorDto dto)
        {
            try
            {
                var doctor = await _doctorService
                    .UpdateAsync(id, dto);

                if (doctor == null)
                {
                    return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Doctor not found",
                        detail: "The requested doctor does not exist.");
                }

                return Ok(doctor);
            }
            catch (ArgumentException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid doctor data",
                    detail: ex.Message);
            }
        }

        // DELETE: api/Doctors/5
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteDoctor(int id)
        {
            try
            {
                var deleted = await _doctorService
                    .DeleteAsync(id);

                if (!deleted)
                {
                    return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Doctor not found",
                        detail: "The requested doctor does not exist.");
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Doctor deletion conflict",
                    detail: ex.Message);
            }
        }

        // GET: api/Doctors/5/slots?date=2026-11-29
        [HttpGet("{id:int}/slots")]
        public async Task<IActionResult> GetAvailableSlots(
            int id,
            [FromQuery] DateOnly? date)
        {
            if (!date.HasValue ||
                date.Value == DateOnly.MinValue ||
                date.Value == DateOnly.MaxValue)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid date",
                    detail: "A valid date is required in yyyy-MM-dd format.");
            }

            var slots = await _doctorService
                .GetAvailableSlotsAsync(id, date.Value);

            if (slots == null)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Doctor not found",
                    detail: "The requested doctor does not exist.");
            }

            return Ok(slots);
        }
    }
}