using HRPortal.Data;
using HRPortal.Models;
using Microsoft.AspNetCore.Mvc;

namespace HRPortal.Controllers
{
    public class PayrollController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PayrollController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var data = _context.Payrolls.ToList();
            return View(data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Employees = _context.Employees.ToList();
            return View(new Payroll());
        }

        [HttpPost]
        public IActionResult Create(Payroll payroll)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Employees = _context.Employees.ToList();
                return View(payroll);
            }

            payroll.NetSalary =
                payroll.BasicSalary +
                payroll.Allowance -
                payroll.Deduction;

            _context.Payrolls.Add(payroll);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult MySalary(int employeeId)
        {
            var data = _context.Payrolls
                .Where(x => x.EmployeeId == employeeId)
                .ToList();

            return View(data);
        }
    }
}
