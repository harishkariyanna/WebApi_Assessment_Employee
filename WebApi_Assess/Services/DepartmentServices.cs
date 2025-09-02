using Microsoft.EntityFrameworkCore;
using WebApi_Assess.Interface;
using WebApi_Assess.Models;

namespace WebApi_Assess.Services
{
    public class DepartmentServices : IDepartment
    {
        private readonly EmployeeDbContext _context;

        public DepartmentServices(EmployeeDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Department>> GetAllDepartmentsAsync()
        {
            return await _context.Departments
                .Include(d => d.Employees)
                .Include(d => d.Manager)
                .ToListAsync();
        }

        public async Task<Department> AddDepartmentAsync(Department department)
        {
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
            return department;
        }

        public async Task<bool> AssignManagerAsync(int departmentId, int employeeId)
        {
            var department = await _context.Departments.FindAsync(departmentId);
            var employee = await _context.Employees.FindAsync(employeeId);

            if (department == null || employee == null)
                return false;

            department.ManagerId = employeeId;
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
