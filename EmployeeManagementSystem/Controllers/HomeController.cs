using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EmployeeManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly IEmployeeRepo _Employeerepo;
        private readonly IDepartmentRepo _dptRepo;

        public HomeController(IEmployeeRepo EmployeeRepo, IDepartmentRepo DepartmentRepo) {
            
        
            _Employeerepo = EmployeeRepo;
            _dptRepo = DepartmentRepo;
   
        }


        public async Task<IActionResult> Index()
        {
            ViewData["TotalEmployees"] = await _Employeerepo.CountAll();
            ViewData["TotalDepartments"] = await _dptRepo.CountAll();
            ViewData["ActiveEmployees"] = await _Employeerepo.CountActive();
            ViewData["InactiveEmployees"] = await _Employeerepo.CountInactive();
            return View();
        }


        public IActionResult Privacy()
        {
            return View();
        }

    }
}
