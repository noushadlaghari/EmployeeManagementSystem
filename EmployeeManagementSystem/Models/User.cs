using Microsoft.AspNetCore.Identity;

namespace EmployeeManagementSystem.Models
{
    public class User:IdentityUser
    {
        public int Id { get; set; }
        public string Name { get; set; }

    }
}
