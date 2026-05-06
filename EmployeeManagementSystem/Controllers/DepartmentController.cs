using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Repositories;
using EmployeeManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {
        private readonly IDepartmentRepo _repo;

        public DepartmentController(IDepartmentRepo repo)
        {
            _repo = repo;
        }
        public async Task<IActionResult> Index()
        {
            var departments = await _repo.GetAllAsync();
            var vm = departments.Select(d => new DepartmentViewModel
            {
                Id = d.Id,
                Name = d.Name,
            });
            return View(vm);
        }
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(DepartmentViewModel model) {

            if (!ModelState.IsValid)
            {
            return View(model);
            }

            var department = new Department()
            {

                Name = model.Name,

            };

            await _repo.AddAsync(department);

            TempData["success"] = "Department Added Successfully!";

            return RedirectToAction("Index", "Department");
            
        
        }


        public async Task<IActionResult> Edit(int id)
        {
            var dpt = await _repo.GetByIdAsync(id);
            var department = new DepartmentViewModel
            {
                Id = dpt.Id,
                Name = dpt.Name,
            };

            if (!ModelState.IsValid)
            {
                return View(department);
            }

            return View(department);
        }

        [HttpPost]

        public async Task<IActionResult> Edit(DepartmentViewModel model) {
        
        
            var department = await _repo.GetByIdAsync(model.Id);

            if(department == null)
            {
                return NotFound();
            }

            department.Name = model.Name;
            await _repo.UpdateAsync(department);

            TempData["success"] = "Department Record Updated Successfully!";
            return RedirectToAction("Index", "Department");
        
        }


        public async Task<IActionResult> Delete(int id)
        {
            var department = await _repo.GetByIdAsync(id);
            if (department == null)
            {

                return NotFound();
            }
            await _repo.DeleteAsync(id);
            TempData["success"] = "Department Deleted Successfully!";

            return RedirectToAction("Index", "Department");

        }
    
    }
}
