using HRPortal.Data;
using HRPortal.Models;
using Microsoft.AspNetCore.Mvc;

namespace HRPortal.Controllers
{
    public class AttendanceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AttendanceController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index(int employeeId)
        {
            var data=_context.Attendances.Where(x=> x.EmployeeId == employeeId).OrderByDescending
                (x=>x.Date).ToList();
            ViewBag.EmployeeId = employeeId;
            return View(data);
        }

        public IActionResult PunchIn(int employeeId) 
        { 
            var today=DateTime.Today;

            var attendance = _context.Attendances.FirstOrDefault(x => x.EmployeeId == employeeId && x.Date == today);

            if (attendance == null)
            {
                attendance = new Attendance
                {
                    EmployeeId = employeeId,
                    Date = today,
                    InTime = DateTime.Now,
                    Status = "Present"
                };
                _context.Attendances.Add(attendance);
            }
            _context.SaveChanges();
            return RedirectToAction("Index",new {employeeId});
        }

        public IActionResult PunchOut(int employeeId)
        {
            var today=DateTime.Today;

            var attendance= _context.Attendances.FirstOrDefault(x=>x.EmployeeId==employeeId && x.Date==today);
            if (attendance != null && attendance.OutTime==null)
            {
                attendance.OutTime = DateTime.Now;
                _context.SaveChanges();
            }
            return RedirectToAction("Index", new { employeeId });
        }
    }
}
