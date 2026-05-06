using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.ViewModels;

namespace EmployeeManagementSystem.Repositories
{
    public interface IDepartmentRepo
    {
        Task<Department> GetByIdAsync(int id);
        Task<List<Department>> GetAllAsync();
        Task AddAsync(Department Department);
        Task UpdateAsync(Department Department);
        Task DeleteAsync(int id);

        Task<int> CountAll();
    }
}
