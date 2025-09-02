using WebApi_Assess.Models;

namespace WebApi_Assess.Interface
{
    public interface IDepartment
    {
        Task<IEnumerable<Department>> GetAllDepartmentsAsync();
        Task<Department> AddDepartmentAsync(Department department);
        Task<bool> AssignManagerAsync(int departmentId, int employeeId);
    }
}
