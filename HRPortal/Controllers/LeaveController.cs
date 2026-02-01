using HRPortal.Data;
using HRPortal.Models;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace HRPortal.Controllers
{
    public class LeaveController : Controller
    {
        private readonly ApplicationDbContext _context;
        public LeaveController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index(int EmployeeId)
        {
            var leaves=_context.Leaves.Where(x => x.EmployeeId == EmployeeId)
                .OrderByDescending(x => x.Fromdate).ToList();
            ViewBag.EmployeeId = EmployeeId;
            return View(leaves);
        }

        [HttpGet]
        public IActionResult Apply(int EmployeeId) 
        {
            ViewBag.EmployeeId = EmployeeId;
            return View();
        }
        [HttpPost]
        public IActionResult Apply(Leave leave)
        {
            leave.Status = "Pending";
            _context.Leaves.Add(leave);
            _context.SaveChanges();
            return RedirectToAction("Index",new {});
        }
        public IActionResult Pending()
        {
            var leaves = _context.Leaves
                .Where(x => x.Status == "Pending")
                .ToList();

            return View(leaves);
        }

        public IActionResult Approve(int id)
        {
            var leave = _context.Leaves.Find(id);
            leave.Status = "Approved";
            _context.SaveChanges();
            return RedirectToAction("Pending");
        }

        public IActionResult Reject(int id)
        {
            var leave = _context.Leaves.Find(id);
            leave.Status = "Rejected";
            _context.SaveChanges();
            return RedirectToAction("Pending");
        }
    }
}
