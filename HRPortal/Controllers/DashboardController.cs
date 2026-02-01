using HRPortal.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRPortal.Controllers
{
    
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DashboardController (ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var today=DateTime.Today;
            int totalEmployees = _context.Employees.Count();
            int presentToday = _context.Attendances.Count(a => a.Date==today && a.Status == "Presnt");
            int absentToday = totalEmployees - presentToday;
            int pendingLeaves = _context.Leaves.Count(l => l.Status =="Pending");
            int approvedLeaves = _context.Leaves.Count(l => l.Status== "Approved");
            int rejectedLeaves = _context.Leaves.Count(l => l.Status == "Rejected");


            decimal totalPayroll = _context.Payrolls.Any()
               ? _context.Payrolls.Sum(p => p.NetSalary)
               : 0;

            // KPI cards
            ViewBag.TotalEmployees = totalEmployees;
            ViewBag.PresentToday = presentToday;
            ViewBag.AbsentToday = absentToday;
            ViewBag.PendingLeaves = pendingLeaves;
            ViewBag.TotalPayroll = totalPayroll;

            // Chart data
            ViewBag.ApprovedLeaves = approvedLeaves;
            ViewBag.RejectedLeaves = rejectedLeaves;

            return View();
        }
    }
}
