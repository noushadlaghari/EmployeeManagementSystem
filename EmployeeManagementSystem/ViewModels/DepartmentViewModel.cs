using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.ViewModels
{
    public class DepartmentViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Department Name is Required!")]
        [Display(Name = "Department Name")]
        [StringLength(50,ErrorMessage ="Department Name cannot exceeds 50 characters!")]
        public string Name {  get; set; }
    }
}
