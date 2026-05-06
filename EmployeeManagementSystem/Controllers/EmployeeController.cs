using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Repositories;
using EmployeeManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagementSystem.Controllers
{

    [Authorize]
    public class EmployeeController : Controller
    {

        private readonly IEmployeeRepo _repo;

        public EmployeeController(IEmployeeRepo repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Index(string query, string sortOrder, int pageNo = 1)
        {
            int pageSize = 5;

            //Sorting
            ViewData["StatusSort"] = sortOrder == "ActiveStatus" ? "InactiveStatus" : "ActiveStatus";
            ViewData["NameSort"] = sortOrder == "name_desc" ? "name_asc" : "name_desc";

            var employees = await _repo.GetPagedAsync(query, sortOrder, pageNo, pageSize);
            var totalRecords = await _repo.CountAsync(query);

            var vm = employees.Select(e => new EmployeeViewModel{
                Id = e.Id,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                Phone = e.Phone,
                Address = e.Address,
                Gender = e.Gender,
                IsActive = e.IsActive,
                DateOfBirth = e.DateOfBirth,
                DepartmentId = e.DepartmentId
            });



            // PAGINATION DATA
            ViewBag.PageNumber = pageNo;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.Query = query;
            ViewBag.SortOrder = sortOrder;


            return View(vm.ToList());
        }
      
        
        public async Task<IActionResult> Add()
        {

           var departments = await _repo.GetAllDepartments();

            ViewBag.Departments = new SelectList(departments, "Id","Name");

            return View();
        }

        [HttpPost]
        public async Task <IActionResult> Add(EmployeeViewModel EmployeeViewModel) {

            if (!ModelState.IsValid) {
                List<Department> Departments = new List<Department>{
                new Department{
                Id = 1,
                Name = "HR"
                },
                new Department{
                Id=2,
                Name = "IT"
                }
            };

                ViewBag.Departments = new SelectList(Departments, "Id", "Name");
                return View();
            }

            var employee = new Employee()
            {
                FirstName= EmployeeViewModel.FirstName,
                LastName= EmployeeViewModel.LastName,
                Email= EmployeeViewModel.Email,
                Address = EmployeeViewModel.Address,
                Phone = EmployeeViewModel.Phone,
                DateOfBirth = EmployeeViewModel.DateOfBirth,
                IsActive = EmployeeViewModel.IsActive,
                DepartmentId = EmployeeViewModel.DepartmentId,
                Gender = EmployeeViewModel.Gender
                
            };
            
            await _repo.AddAsync(employee);
            TempData["success"] = "Employee Record Added Successfully!";
            return RedirectToAction("Index", "Employee");


            

        }

       
    public async Task<IActionResult> Edit(int  id)
        {

            

            var department = await _repo.GetAllDepartments();
            ViewBag.Departments = new SelectList(department, "Id", "Name");


            var emp = await _repo.GetByIdAsync(id);


            var employee = new EmployeeViewModel
            {
                FirstName = emp.FirstName,
                LastName = emp.LastName,
                Email = emp.Email,
                Phone = emp.Phone,
                Address = emp.Address,
                Gender = emp.Gender,
                DateOfBirth = emp.DateOfBirth,
                Id = emp.Id,
                DepartmentId = emp.DepartmentId,
        
            };

            return View(employee);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(EmployeeViewModel EmployeeViewModel) {


            if (!ModelState.IsValid)
            {
                return View(EmployeeViewModel);
            }

            var employee = await _repo.GetByIdAsync(EmployeeViewModel.Id);

            if (employee == null) {


                return NotFound();
            
            }

            employee.FirstName = EmployeeViewModel.FirstName;
            employee.LastName = EmployeeViewModel.LastName;
            employee.Gender = EmployeeViewModel.Gender;
            employee.DateOfBirth = EmployeeViewModel.DateOfBirth;
            employee.Email = EmployeeViewModel.Email;
            employee.Phone = EmployeeViewModel.Phone;
            employee.Address = EmployeeViewModel.Address;
            employee.IsActive = EmployeeViewModel.IsActive;
            employee.DepartmentId = EmployeeViewModel.DepartmentId;
           

            await _repo.UpdateAsync(employee);
            TempData["success"] = "Employee Record Updated Successfully!";
            return RedirectToAction("Index", "Employee");
        

        
        }

        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _repo.GetByIdAsync(id);

            if (employee == null) {

                return NotFound();
            }

            await _repo.DeleteAsync(id);

            TempData["success"] = "Employee Deleted Successfully!";
            return RedirectToAction("Index", "Employee");
        }
}
    }
