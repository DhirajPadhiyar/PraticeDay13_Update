using Microsoft.AspNetCore.Mvc;
using PraticeDay13_Update.Data;
using PraticeDay13_Update.Models;

namespace PraticeDay13_Update.Controllers
{
    public class EMPsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public EMPsController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult InsertData()
        {
            return View();
        }
        [HttpPost]
        public IActionResult InsertData(EMP emp)
        {
            if(!ModelState.IsValid)
            {
                return View(emp);
            }

            _context.EMPs.Add(emp);
            _context.SaveChanges();
            return RedirectToAction("ShowData");
        }
        public IActionResult ShowData(string searchText)
        {
            var emp = _context.EMPs.AsQueryable();
            if(!string.IsNullOrEmpty(searchText))
            {
                 emp = emp.Where(e=>e.Name.ToLower().Contains(searchText.ToLower()));
            }
            var emps = emp.ToList();

            ViewBag.TotalValue= emps.Sum(e=>e.Salary);
            return View(emps);
        }
        public IActionResult UpdateData(int id)
        {
            var emp=_context.EMPs.Find(id);
            return View(emp);
        }
        [HttpPost]
        public IActionResult UpdateData(EMP emp)
        {
            _context.EMPs.Update(emp);
            _context.SaveChanges();
            return RedirectToAction("ShowData");
        }
    }
}
