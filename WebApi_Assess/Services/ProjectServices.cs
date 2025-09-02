using Microsoft.EntityFrameworkCore;
using WebApi_Assess.Interface;
using WebApi_Assess.Models;

namespace WebApi_Assess.Services
{
    public class ProjectServices : IProject
    {
        private readonly EmployeeDbContext _context;

        public ProjectServices(EmployeeDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Project>> GetAllProjectsAsync()
        {
            return await _context.Projects
                .Include(p => p.Employees)
                .ToListAsync();
        }

        public async Task<Project> AddProjectAsync(Project project, int presentId, string Role)
        {
            if (Role != "Admin")
                throw new UnauthorizedAccessException("Only Admin can add projects.");

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
            return project;
        }
    }
}
