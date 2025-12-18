using ExpenseManagementSystem.Data;
using ExpenseManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Linq;

namespace ExpenseManagementSystem.Controllers
{
    [Authorize]
    public class IncomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public IncomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Income/Index
        public IActionResult Index()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var incomes = _context.Incomes
                .Where(i => i.UserId == userId)
                .OrderByDescending(i => i.Date)
                .ToList();

            // Show success message if any
            ViewBag.SuccessMessage = TempData["SuccessMessage"];

            return View(incomes);
        }

        // GET: /Income/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Income/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Income income)
        {
            if (!ModelState.IsValid) return View(income);

            income.UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            income.Date = DateTime.Now;

            _context.Incomes.Add(income);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Income added successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Income/Edit/{id}
        public IActionResult Edit(int id)
        {
            var income = _context.Incomes.Find(id);
            if (income == null) return NotFound();
            return View(income);
        }

        // POST: /Income/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Income income)
        {
            if (!ModelState.IsValid) return View(income);

            var existing = _context.Incomes.Find(income.Id);
            if (existing == null) return NotFound();

            existing.Amount = income.Amount;
            existing.Category = income.Category;
            existing.Description = income.Description;

            _context.SaveChanges();

            TempData["SuccessMessage"] = "Income updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Income/Delete/{id}
        public IActionResult Delete(int id)
        {
            var income = _context.Incomes.Find(id);
            if (income == null) return NotFound();
            return View(income);
        }

        // POST: /Income/Delete/{id}
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var income = _context.Incomes.Find(id);
            if (income == null) return NotFound();

            _context.Incomes.Remove(income);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Income deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
