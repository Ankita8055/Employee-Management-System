using System.Security.Claims;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize]
    public class LeaveController : Controller
    {
        private readonly ILeaveService _leaveService;
        private readonly IEmployeeService _employeeService;

        public LeaveController(ILeaveService leaveService, IEmployeeService employeeService)
        {
            _leaveService = leaveService;
            _employeeService = employeeService;
        }

        // GET: Leave
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirst("EmployeeId")?.Value ?? "0");
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            IEnumerable<Leave> leaves;

            if (role == "Admin")
            {
                leaves = await _leaveService.GetLeavesAsync(); // All
            }
            else if (role == "Manager")
            {
                // Requirement: Managers can view team leaves.
                // Assuming "Team" means same Department?
                // Or simply all leaves to Approve?
                // For simplicity: All leaves or I'd filter by Department.
                // Let's filter by same Department.
                var me = await _employeeService.GetEmployeeByIdAsync(userId);
                var allLeaves = await _leaveService.GetLeavesAsync();
                
                // Filter: Leave.Employee.DepartmentId == My.DepartmentId
                // OR just All for Manager if they manage everything.
                // Requirement: "Managers can view team leaves"
                // I will filter by Department.
                leaves = allLeaves.Where(l => l.Employee?.DepartmentId == me?.DepartmentId);
            }
            else
            {
                // Employee: Only own
                leaves = await _leaveService.GetLeavesAsync(userId);
            }

            return View(leaves);
        }

        // GET: Leave/Create
        [Authorize(Roles = "Employee")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Leave/Create
        [HttpPost]
        [Authorize(Roles = "Employee")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Leave leave)
        {
            var userId = int.Parse(User.FindFirst("EmployeeId")?.Value ?? "0");
            leave.EmployeeId = userId;
            leave.Status = LeaveStatus.Pending;
            leave.AppliedDate = DateTime.Now;

            // Remove nav prop validation
            ModelState.Remove("Employee");

            if (ModelState.IsValid)
            {
                try
                {
                    await _leaveService.ApplyLeaveAsync(leave);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex) // InvalidLeaveDateException
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return View(leave);
        }

        // POST: Leave/Approve/5
        [HttpPost]
        [Authorize(Roles = "Manager,Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            try
            {
                await _leaveService.ApproveLeaveAsync(id);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Leave/Reject/5
        [HttpPost]
        [Authorize(Roles = "Manager,Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
             try
            {
                await _leaveService.RejectLeaveAsync(id);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
