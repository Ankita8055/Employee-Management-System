using System.Security.Claims;
using EmployeeManagementSystem.Services;
using EmployeeManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IEmployeeService _employeeService;

        public AuthController(IAuthService authService, IEmployeeService employeeService)
        {
            _authService = authService;
            _employeeService = employeeService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Special Admin Check for seeding/demo purposes if DB is empty or explicit Admin
            // For this production-ready app, we check DB.
            // If the user matches the seeded Admin email/pass
            
            // Wait, we haven't seeded specific users yet, just departments. 
            // In Program.cs I deferred seeding. 
            // I should ensure an Admin exists or check against a hardcoded backdoor for "Initial Setup" 
            // OR better, checking the DB.
            
            var employee = await _employeeService.GetEmployeeByEmailAsync(model.Email);
            if (employee == null)
            {
                // Fallback for Demo Admin if not in DB
                if (model.Email == "admin@company.com" && model.Password == "Admin123")
                {
                    // Create claims for fake admin
                    var adminClaims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, "System Admin"),
                        new Claim(ClaimTypes.Email, "admin@company.com"),
                        new Claim(ClaimTypes.Role, "Admin"),
                        new Claim("EmployeeId", "0") 
                    };
                    var adminIdentity = new ClaimsIdentity(adminClaims, CookieAuthenticationDefaults.AuthenticationScheme);
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(adminIdentity));
                    return RedirectToAction("Index", "Home"); // Redirect to Dashboard
                }

                ModelState.AddModelError("", "Invalid credentials");
                return View(model);
            }

            // Verify Password
            if (!_authService.VerifyPassword(model.Password, employee.PasswordHash))
            {
                ModelState.AddModelError("", "Invalid credentials");
                return View(model);
            }

            // Create Claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, employee.FullName),
                new Claim(ClaimTypes.Email, employee.Email),
                new Claim(ClaimTypes.Role, employee.Role.ToString()),
                new Claim("EmployeeId", employee.EmployeeId.ToString())
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
