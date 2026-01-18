using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Services
{
    public class LeaveStatusEventArgs : EventArgs
    {
        public int LeaveId { get; set; }
        public LeaveStatus Status { get; set; }
    }

    public delegate Task LeaveStatusChangedEventHandler(object sender, LeaveStatusEventArgs e);

    public interface ILeaveService
    {
        event LeaveStatusChangedEventHandler OnLeaveStatusChanged;
        Task<IEnumerable<Leave>> GetLeavesAsync(int? employeeId = null);
        Task<Leave?> GetLeaveByIdAsync(int id);
        Task ApplyLeaveAsync(Leave leave);
        Task ApproveLeaveAsync(int leaveId);
        Task RejectLeaveAsync(int leaveId);
    }

    public class LeaveService : ILeaveService
    {
        private readonly AppDbContext _context;

        public event LeaveStatusChangedEventHandler? OnLeaveStatusChanged;

        public LeaveService(AppDbContext context)
        {
            _context = context;
            // Subscribe to the event strictly for the requirement
            this.OnLeaveStatusChanged += LeaveStatusChangedLogHandler;
        }

        private async Task LeaveStatusChangedLogHandler(object sender, LeaveStatusEventArgs e)
        {
            // Requirement: Log leave history when Approved or Rejected
            if (e.Status == LeaveStatus.Approved || e.Status == LeaveStatus.Rejected)
            {
                var history = new LeaveHistory
                {
                    LeaveId = e.LeaveId,
                    Status = e.Status.ToString(),
                    ChangedDate = DateTime.Now,
                    Remarks = $"Leave was {e.Status}."
                };
                _context.LeaveHistories.Add(history);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Leave>> GetLeavesAsync(int? employeeId = null)
        {
            var query = _context.Leaves.Include(l => l.Employee).AsQueryable();
            if (employeeId.HasValue)
            {
                query = query.Where(l => l.EmployeeId == employeeId.Value);
            }
            return await query.OrderByDescending(l => l.AppliedDate).ToListAsync();
        }

        public async Task<Leave?> GetLeaveByIdAsync(int id)
        {
            return await _context.Leaves.Include(l => l.Employee).FirstOrDefaultAsync(l => l.LeaveId == id);
        }

        public async Task ApplyLeaveAsync(Leave leave)
        {
            if (leave.FromDate > leave.ToDate)
                throw new InvalidLeaveDateException("From Date cannot be greater than To Date.");
            
            if (leave.FromDate < DateTime.Now.Date)
                throw new InvalidLeaveDateException("Cannot apply for past dates.");

            _context.Leaves.Add(leave);
            await _context.SaveChangesAsync();
        }

        public async Task ApproveLeaveAsync(int leaveId)
        {
            var leave = await _context.Leaves.FindAsync(leaveId);
            if (leave == null) throw new Exception("Leave not found"); // Should use custom exception maybe
            
            leave.Status = LeaveStatus.Approved;
            await _context.SaveChangesAsync();

            // Fire Event
            if (OnLeaveStatusChanged != null)
            {
                await OnLeaveStatusChanged.Invoke(this, new LeaveStatusEventArgs { LeaveId = leave.LeaveId, Status = LeaveStatus.Approved });
            }
        }

        public async Task RejectLeaveAsync(int leaveId)
        {
            var leave = await _context.Leaves.FindAsync(leaveId);
            if (leave == null) throw new Exception("Leave not found");

            leave.Status = LeaveStatus.Rejected;
            await _context.SaveChangesAsync();

            // Fire Event
            if (OnLeaveStatusChanged != null)
            {
                await OnLeaveStatusChanged.Invoke(this, new LeaveStatusEventArgs { LeaveId = leave.LeaveId, Status = LeaveStatus.Rejected });
            }
        }
    }
}
