using Microsoft.AspNetCore.Mvc;
using WebApi_Assess.Interface;
using WebApi_Assess.Models;

namespace WebApi_Assess.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly IProject _projectService;

        public ProjectController(IProject projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProjects()
        {
            var projects = await _projectService.GetAllProjectsAsync();
            return Ok(projects);
        }

        [HttpPost]
        public async Task<IActionResult> AddProject([FromBody] Project project, [FromQuery] int presentId, [FromQuery] string Role)
        {
            try
            {
                var newProject = await _projectService.AddProjectAsync(project, presentId, Role);
                return CreatedAtAction(nameof(GetAllProjects), new { id = newProject.ProjectId }, newProject);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
        }
    }
}
