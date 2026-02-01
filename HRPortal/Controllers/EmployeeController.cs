using HRPortal.Data;
using HRPortal.Models;
using Microsoft.AspNetCore.Mvc;

namespace HRPortal.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Employee/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Employee/Create
        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            if (!ModelState.IsValid)
            {
                return View(emp);
            }

            _context.Employees.Add(emp);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // GET: Employee/Index
        public IActionResult Index()
        {
            return View(_context.Employees.ToList());
        }

        [HttpGet]
        public IActionResult Edit(int id)
        { 
            var emp=_context.Employees.Find(id);
            if (emp == null)
            
                return NotFound();

                return View(emp);   
        }
        [HttpPost]
        public IActionResult Edit(Employee emp)
        {
            if (!ModelState.IsValid)
            return View(emp);
            _context.Employees.Update(emp);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]

        public IActionResult Delete(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null)
                return NotFound();

            _context.Employees.Remove(emp);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
