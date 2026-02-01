using System.ComponentModel.DataAnnotations;

namespace HRPortal.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        [Required]
        public string EmpCode { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        public DateTime DOJ { get; set; }

        public decimal Salary { get; set; }
    }
}
