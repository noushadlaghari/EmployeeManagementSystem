using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Repositories
{
    public interface IEmployeeRepo
    {
        Task<Employee> GetByIdAsync(int id);
        Task<List<Employee>> GetAllAsync();
        Task AddAsync(Employee Employee);
        Task UpdateAsync(Employee Employee);
        Task DeleteAsync(int id);
        Task<List<Employee>> Search(string query);
        Task <List<Department>> GetAllDepartments();

        Task<List<Employee>> GetPagedAsync(string query, string sortOrder, int pageNo, int pageSize);

        Task<int> CountAsync(string query);

        Task<int> CountAll();


        Task<int> CountActive();

        Task<int> CountInactive();
    }
}
