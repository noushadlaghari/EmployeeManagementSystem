using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    public class AuthController : Controller
    {

        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public AuthController(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }


        
        public IActionResult Register()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        public IActionResult Login()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel vm)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var result = await _signInManager.PasswordSignInAsync(vm.Email, vm.Password, false, false);

            if (result.Succeeded) {

                TempData["success"] = "Successfully Logged In!";
                return RedirectToAction("Index","Home");

            }
           
            TempData["error"] = "Invalid Credentials!";
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel vm) {

            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var user = new User
            {
                Name = vm.Name,
                Email = vm.Email,
                UserName = vm.Email
                

            };
            var result = await _userManager.CreateAsync(user, vm.Password);

            if (result.Succeeded) {


                await _signInManager.SignInAsync(user, false);

                TempData["success"] = "You are Registered Successfully!";

                return RedirectToAction("Index","Home");
            
            }
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);
            return View(vm);
        


        
        }

        public async Task<IActionResult> Logout()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Auth");
            }
            await _signInManager.SignOutAsync();

            TempData["success"] = "You are Logged Out Successfully!";
            return RedirectToAction("Login","Auth");
        }

    }
}
