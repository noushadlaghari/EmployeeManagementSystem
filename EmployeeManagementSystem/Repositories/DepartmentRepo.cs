using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Repositories
{
    public class DepartmentRepo : IDepartmentRepo
    {
        private readonly AppDbContext _context;

        public DepartmentRepo(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Department Department)
        {
            await _context.Departments.AddAsync(Department);
            await _context.SaveChangesAsync();
        }

        public async Task<int> CountAll()
        {
            return await _context.Departments.CountAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var dpt = await _context.Departments.FindAsync(id);
            if (dpt != null)
            {
            _context.Departments.Remove(dpt);
            await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Department>> GetAllAsync()
        {
            return await _context.Departments.ToListAsync();
        }

        public async Task<Department> GetByIdAsync(int id)
        {
            return await _context.Departments.FindAsync(id);
        }

        public async Task UpdateAsync(Department Department)
        {
            _context.Departments.Update(Department);
            await _context.SaveChangesAsync();
        }
    }
}
