using Microsoft.EntityFrameworkCore;
using WebApi_Assess.Interface;
using WebApi_Assess.Models;

namespace WebApi_Assess.Services
{
    public class EmployeeServices : IEmployee
    {
        private readonly EmployeeDbContext _context;

        public EmployeeServices(EmployeeDbContext context)
        {
            _context = context;
        }
        public async Task<Employee> AddEmployeeAsync(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            return await _context.Employees.Include(e => e.Department).ToListAsync();
        }

        public async Task<Employee?> GetEmployeeByIdAsync(int id, int presentId, string Role)
        {
            var employee = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Projects)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null) 
                return null;

            if (Role == "Admin") 
                return employee;

            if (Role == "Employee" && presentId == id) 
                return employee;

            return null;
        }

        public async Task<Employee> UpdateEmployeeAsync(int id, Employee employee)
        {
            var e = await _context.Employees.FindAsync(id);
            e.Name = employee.Name;
            e.Email = employee.Email;
            e.Role = employee.Role;
            e.DepartmentId = employee.DepartmentId;
            await _context.SaveChangesAsync();
            return e;
        }
    }
}
