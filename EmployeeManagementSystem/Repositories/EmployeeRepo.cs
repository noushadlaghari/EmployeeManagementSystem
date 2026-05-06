using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Repositories
{
    public class EmployeeRepo : IEmployeeRepo
    {
        private readonly AppDbContext _context;

        public EmployeeRepo(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Employee Employee)
        {

            await _context.Employees.AddAsync(Employee);
            await _context.SaveChangesAsync();
           
        }

        public async Task DeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee != null) { 

                 _context.Employees.Remove(employee);
                 await _context.SaveChangesAsync();

            }
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            return await _context.Employees.ToListAsync();
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            return await _context.Employees.FindAsync(id);
        }

        public async Task UpdateAsync(Employee Employee)
        {
             _context.Employees.Update(Employee);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Department>>GetAllDepartments()
        {
            return await _context.Departments.ToListAsync();
        }

        public async Task<List<Employee>> Search(string query)
        {

            return await _context.Employees.Where(e => e.FirstName.Contains(query) || e.LastName.Contains(query)).ToListAsync();

        }

        public async Task<List<Employee>> GetPagedAsync(string query, string sortOrder, int pageNo, int pageSize)
        {
            var data = _context.Employees.AsQueryable();

            if (!string.IsNullOrEmpty(query))
            {
                data = data.Where(e=>e.FirstName.Contains(query)||e.LastName.Contains(query));
            }

            data = sortOrder switch
            {
                "name_desc" => data.OrderByDescending(e => e.FirstName),
                "name_asc" => data.OrderBy(e => e.FirstName),
                "InactiveStatus" => data.OrderBy(e => e.IsActive),
                "ActiveStatus" => data.OrderByDescending(e => e.IsActive),
                _ => data.OrderBy(e => e.FirstName)
            };

            return await data.Skip((pageNo - 1) * pageSize).Take(pageSize).ToListAsync();


        }

        public async Task<int> CountAsync(string query)
        {
            var data = _context.Employees.AsQueryable();

            if (!string.IsNullOrEmpty(query))
            {
                data = data.Where(e =>
                    e.FirstName.Contains(query) ||
                    e.LastName.Contains(query) ||
                    e.Email.Contains(query));
            }

            return await data.CountAsync();
        }

        public async Task<int> CountAll()
        {
            return await _context.Employees.CountAsync();
        }

        public async Task<int> CountActive()
        {
            return await _context.Employees.CountAsync(e => e.IsActive == true);
        }

        public async Task<int> CountInactive()
        {
            return await _context.Employees.CountAsync(e => e.IsActive == false);

        }
    }
}
