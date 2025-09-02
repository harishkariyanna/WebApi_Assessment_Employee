using Microsoft.AspNetCore.Mvc;
using WebApi_Assess.Interface;
using WebApi_Assess.Models;

namespace WebApi_Assess.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartment _departmentService;

        public DepartmentController(IDepartment departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDepartments()
        {
            var departments = await _departmentService.GetAllDepartmentsAsync();
            return Ok(departments);
        }

        [HttpPost]
        public async Task<IActionResult> AddDepartment([FromBody] Department department, [FromQuery] string Role)
        {
            if (Role != "Admin")
                return Unauthorized("Only Admin can add departments.");

            var createdDepartment = await _departmentService.AddDepartmentAsync(department);
            return CreatedAtAction(nameof(GetAllDepartments), new { id = createdDepartment.DepartmentId }, createdDepartment);
        }

        [HttpPut("{departmentId}/assign-manager/{employeeId}")]
        public async Task<IActionResult> AssignManager(int departmentId, int employeeId, [FromQuery] string Role)
        {
            if (Role != "Admin")
                return Unauthorized("Only Admin can assign managers.");

            var result = await _departmentService.AssignManagerAsync(departmentId, employeeId);
            if (!result)
                return NotFound("Department or Employee not found.");

            return Ok("Manager assigned successfully.");
        }
    }
}
