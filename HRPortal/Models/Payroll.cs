using System.ComponentModel.DataAnnotations;

namespace HRPortal.Models
{
    public class Payroll
    {
        public int PayrollId { get; set; }

        public int EmployeeId { get; set; }

        [Required]
        public string Month { get; set; }   // Jan-2026

        public decimal BasicSalary { get; set; }
        public decimal Allowance { get; set; }
        public decimal Deduction { get; set; }

        public decimal NetSalary { get; set; }
    }
}
