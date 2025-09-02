using WebApi_Assess.Models;

namespace WebApi_Assess.Interface
{
    public interface IProject
    {
        Task<IEnumerable<Project>> GetAllProjectsAsync();
        Task<Project> AddProjectAsync(Project project, int presentId, string Role);

    }
}
