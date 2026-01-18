using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementSystem.Models
{
    public class LeaveHistory
    {
        [Key]
        public int Id { get; set; }
        public int LeaveId { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime ChangedDate { get; set; } = DateTime.Now;
        public string Remarks { get; set; } = string.Empty;
    }
}
