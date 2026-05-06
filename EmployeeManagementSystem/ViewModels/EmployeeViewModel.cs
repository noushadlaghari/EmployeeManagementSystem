using EmployeeManagementSystem.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementSystem.ViewModels
{
    public class EmployeeViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="First Name is Required!")]
        [StringLength(50,ErrorMessage ="First Name Not Exceed 50 Characters!")]
        public string FirstName {  get; set; }

        [Required(ErrorMessage = "Last Name is Required!")]
        [StringLength(50, ErrorMessage = "Last Name Not Exceed 50 Characters!")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Date of Birth is Required!")]
        [DataType(DataType.Date)]
        [Display(Name ="Date of Birth")]
        public DateTime DateOfBirth {  get; set; }

        [Required(ErrorMessage ="Phone No is Required!")]
        [Phone(ErrorMessage = "Invalid Phone No")]
        public string Phone {  get; set; }

        [Required(ErrorMessage ="Email is Required!")]
        [EmailAddress(ErrorMessage ="Invalid Email!")]
        public string Email {  get; set; }

        [Required(ErrorMessage ="Address is Required!")]
        [StringLength(200,ErrorMessage ="Address cannot exceeds 200 characters")]
        public string Address {  get; set; }

        [Required(ErrorMessage ="Gender Is Required!")]
        public string Gender {  get; set; }

        public bool IsActive { get; set; }

        [Required(ErrorMessage ="Deparment is Required!")]
        [ForeignKey("Department")]
        public int DepartmentId {  get; set; }
        public Department? Department { get; set; }
    }
}
