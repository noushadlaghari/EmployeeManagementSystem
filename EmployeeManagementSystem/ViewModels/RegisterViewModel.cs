using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.ViewModels
{
    public class RegisterViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Name is Required!")]
        [StringLength(50,ErrorMessage ="Name cannot exceed 50 Characters!")]
        public string Name { get; set; }

        [Required(ErrorMessage ="Email is Required!")]
        [EmailAddress(ErrorMessage="Invalid Email!")]
        public string Email { get; set; }
        
        [Required(ErrorMessage ="Password is Required!")]
        [StringLength(30, MinimumLength =8, ErrorMessage = "Password must be between 8 and 30 characters!")]
        [DataType(DataType.Password)]
        public string Password {  get; set; }



        [Required(ErrorMessage="Confirm Password is Required!")]
        [Compare("Password",ErrorMessage ="Confirm Password Doesn't Match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword {  get; set; }

    }
}
