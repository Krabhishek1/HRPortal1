using System.ComponentModel.DataAnnotations;

namespace HRPortal.Models
{
    public class Leave
    {
        public int LeaveId { get; set; }
        public int EmployeeId { get; set; }
        [Required]
        public string LeaveType { get; set; }
        [Required]
        public DateTime Fromdate { get; set; }
        [Required]
        public DateTime Todate { get;set; }
        public string Reason { get; set; }
        public string Status { get; set; }
    }
}
