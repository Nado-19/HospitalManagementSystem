using Microsoft.AspNetCore.Authorization;
using HospitalManagementAPI.DTOs.Common;
using HospitalManagementAPI.DTOs.Departments;
using HospitalManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementAPI.Areas.Departments.Controllers
{
    [Area("Departments")]
    [Route("api/[area]")]
    [ApiController]
    [Authorize(Roles = "Admin,Receptionist")]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentsController(
            IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        // GET: api/Departments
        [HttpGet]
        public async Task<IActionResult> GetDepartments(
            [FromQuery] PaginationQuery query)
        {
            var result = await _departmentService
                .GetAllAsync(query);

            // Preserve compatibility with existing UI
            if (!query.Page.HasValue &&
                !query.PageSize.HasValue)
            {
                return Ok(result.Items);
            }

            return Ok(result);
        }

        // GET: api/Departments/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetDepartment(int id)
        {
            var department = await _departmentService
                .GetByIdAsync(id);

            if (department == null)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Department not found",
                    detail: "The requested department does not exist.");
            }

            return Ok(department);
        }

        // POST: api/Departments
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateDepartment(
            [FromBody] CreateDepartmentDto dto)
        {
            var department = await _departmentService
                .CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetDepartment),
                new { id = department.Id },
                department);
        }

        // PUT: api/Departments/5
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateDepartment(
            int id,
            [FromBody] UpdateDepartmentDto dto)
        {
            var department = await _departmentService
                .UpdateAsync(id, dto);

            if (department == null)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Department not found",
                    detail: "The requested department does not exist.");
            }

            return Ok(department);
        }

        // DELETE: api/Departments/5
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            try
            {
                var deleted = await _departmentService
                    .DeleteAsync(id);

                if (!deleted)
                {
                    return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Department not found",
                        detail: "The requested department does not exist.");
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Department deletion conflict",
                    detail: ex.Message);
            }
        }
    }
}