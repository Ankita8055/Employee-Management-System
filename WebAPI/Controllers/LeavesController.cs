using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeavesController : ControllerBase
    {
        private readonly ILeaveService _leaveService;

        public LeavesController(ILeaveService leaveService)
        {
            _leaveService = leaveService;
        }

        // GET: api/leaves
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Leave>>> GetLeaves()
        {
            var leaves = await _leaveService.GetLeavesAsync();
            return Ok(leaves);
        }

        // POST: api/leaves
        [HttpPost]
        public async Task<ActionResult<Leave>> PostLeave(Leave leave)
        {
             if (!ModelState.IsValid) return BadRequest(ModelState);

             try
             {
                 await _leaveService.ApplyLeaveAsync(leave);
                 return CreatedAtAction(nameof(GetLeaves), new { id = leave.LeaveId }, leave);
             }
             catch(Exception ex)
             {
                 return BadRequest(ex.Message);
             }
        }

        // PUT: api/leaves/5/approve
        [HttpPut("{id}/approve")]
        public async Task<IActionResult> ApproveLeave(int id)
        {
            try
            {
                await _leaveService.ApproveLeaveAsync(id);
                return NoContent();
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/leaves/5/reject
        [HttpPut("{id}/reject")]
        public async Task<IActionResult> RejectLeave(int id)
        {
            try
            {
                await _leaveService.RejectLeaveAsync(id);
                return NoContent();
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
