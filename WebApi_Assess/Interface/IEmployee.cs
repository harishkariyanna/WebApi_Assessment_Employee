using WebApi_Assess.Models;

namespace WebApi_Assess.Interface
{
    public interface IEmployee 
    {
        Task<IEnumerable<Employee>> GetAllEmployeesAsync(); 
        Task<Employee?> GetEmployeeByIdAsync(int id, int presentId, string Role);

        Task<Employee> AddEmployeeAsync(Employee employee);
        Task<Employee> UpdateEmployeeAsync(int id, Employee employee);
        Task<bool> DeleteEmployeeAsync(int id);
    }
}