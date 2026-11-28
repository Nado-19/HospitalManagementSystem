using Microsoft.AspNetCore.Authorization;
using HospitalManagementAPI.DTOs.Appointments;
using HospitalManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementAPI.Areas.Appointments.Controllers
{
    [Area("Appointments")]
    [Route("api/[area]")]
    [ApiController]
    [Authorize(Roles = "Admin,Receptionist")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(
            IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        // GET: api/Appointments
        [HttpGet]
        public async Task<IActionResult> GetAppointments(
            [FromQuery] AppointmentQuery query)
        {
            try
            {
                var result = await _appointmentService
                    .GetAllAsync(query);

                // Preserve compatibility with existing UI
                if (!query.Page.HasValue &&
                    !query.PageSize.HasValue)
                {
                    return Ok(result.Items);
                }

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid appointment query",
                    detail: ex.Message);
            }
        }

        // GET: api/Appointments/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetAppointment(int id)
        {
            var appointment = await _appointmentService
                .GetByIdAsync(id);

            if (appointment == null)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Appointment not found",
                    detail: $"Appointment with ID {id} was not found.");
            }

            return Ok(appointment);
        }

        // POST: api/Appointments
        [HttpPost]
        public async Task<IActionResult> CreateAppointment(
            [FromBody] CreateAppointmentDto dto)
        {
            try
            {
                var appointment = await _appointmentService
                    .CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetAppointment),
                    new { id = appointment.Id },
                    appointment);
            }
            catch (ArgumentException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid appointment",
                    detail: ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Booking conflict",
                    detail: ex.Message);
            }
        }

        // PUT: api/Appointments/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAppointment(
            int id,
            [FromBody] UpdateAppointmentDto dto)
        {
            try
            {
                var appointment = await _appointmentService
                    .UpdateAsync(id, dto);

                if (appointment == null)
                {
                    return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Appointment not found",
                        detail: $"Appointment with ID {id} was not found.");
                }

                return Ok(appointment);
            }
            catch (ArgumentException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid appointment update",
                    detail: ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Booking conflict",
                    detail: ex.Message);
            }
        }

        // PATCH: api/Appointments/5/status
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromBody] UpdateAppointmentStatusDto dto)
        {
            try
            {
                var appointment = await _appointmentService
                    .UpdateStatusAsync(id, dto);

                if (appointment == null)
                {
                    return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Appointment not found",
                        detail: $"Appointment with ID {id} was not found.");
                }

                return Ok(appointment);
            }
            catch (ArgumentException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid status transition",
                    detail: ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Appointment conflict",
                    detail: ex.Message);
            }
        }

        // DELETE: api/Appointments/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            var deleted = await _appointmentService
                .DeleteAsync(id);

            if (!deleted)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Appointment not found",
                    detail: $"Appointment with ID {id} was not found.");
            }

            return NoContent();
        }
    }
}