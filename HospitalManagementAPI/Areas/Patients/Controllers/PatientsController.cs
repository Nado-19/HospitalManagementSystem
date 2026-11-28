using Microsoft.AspNetCore.Authorization;
using HospitalManagementAPI.DTOs.Common;
using HospitalManagementAPI.DTOs.Patients;
using HospitalManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementAPI.Areas.Patients.Controllers
{
    [Area("Patients")]
    [Route("api/[area]")]
    [ApiController]
    [Authorize(Roles = "Admin,Receptionist")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(
            IPatientService patientService)
        {
            _patientService = patientService;
        }

        // GET: api/Patients
        [HttpGet]
        public async Task<IActionResult> GetPatients(
            [FromQuery] PaginationQuery query)
        {
            var result = await _patientService
                .GetAllAsync(query);

            // Preserve compatibility with existing UI
            if (!query.Page.HasValue &&
                !query.PageSize.HasValue)
            {
                return Ok(result.Items);
            }

            return Ok(result);
        }

        // GET: api/Patients/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetPatient(int id)
        {
            var patient = await _patientService
                .GetByIdAsync(id);

            if (patient == null)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Patient not found",
                    detail: $"Patient with ID {id} was not found.");
            }

            return Ok(patient);
        }

        // POST: api/Patients
        [HttpPost]
        public async Task<IActionResult> CreatePatient(
            [FromBody] CreatePatientDto dto)
        {
            try
            {
                var patient = await _patientService
                    .CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetPatient),
                    new { id = patient.Id },
                    patient);
            }
            catch (ArgumentException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid patient information",
                    detail: ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Duplicate MRN",
                    detail: ex.Message);
            }
        }

        // PUT: api/Patients/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdatePatient(
            int id,
            [FromBody] UpdatePatientDto dto)
        {
            try
            {
                var patient = await _patientService
                    .UpdateAsync(id, dto);

                if (patient == null)
                {
                    return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Patient not found",
                        detail: $"Patient with ID {id} was not found.");
                }

                return Ok(patient);
            }
            catch (ArgumentException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid patient information",
                    detail: ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Duplicate MRN",
                    detail: ex.Message);
            }
        }

        // DELETE: api/Patients/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletePatient(int id)
        {
            try
            {
                var deleted = await _patientService
                    .DeleteAsync(id);

                if (!deleted)
                {
                    return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Patient not found",
                        detail: $"Patient with ID {id} was not found.");
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Cannot delete patient",
                    detail: ex.Message);
            }
        }

        // GET: api/Patients/5/appointments
        [HttpGet("{id:int}/appointments")]
        public async Task<IActionResult> GetPatientAppointments(
            int id)
        {
            var history = await _patientService
                .GetAppointmentHistoryAsync(id);

            if (history == null)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Patient not found",
                    detail: $"Patient with ID {id} was not found.");
            }

            return Ok(history);
        }
    }
}