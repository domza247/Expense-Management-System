using ExpenseManagementSystem.Data;
using ExpenseManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Linq;

namespace ExpenseManagementSystem.Controllers
{
    [Authorize]
    public class ExpenseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExpenseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Expense
        public IActionResult Index()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var expenses = _context.Expenses
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.Date)
                .ToList();

            ViewBag.SuccessMessage = TempData["SuccessMessage"];
            return View(expenses);
        }

        // GET: /Expense/Create
        public IActionResult Create()
        {
            ViewData["Title"] = "Add Expense";
            ViewData["Action"] = "Create";
            ViewData["ButtonText"] = "Save Expense";
            return View("Form", new Expense());
        }

        // POST: /Expense/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Expense expense)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Add Expense";
                ViewData["Action"] = "Create";
                ViewData["ButtonText"] = "Save Expense";
                return View("Form", expense);
            }

            expense.UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            expense.Date = DateTime.Now;

            _context.Expenses.Add(expense);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Expense added successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Expense/Edit/{id}
        public IActionResult Edit(int id)
        {
            var expense = _context.Expenses.Find(id);
            if (expense == null) return NotFound();

            ViewData["Title"] = "Edit Expense";
            ViewData["Action"] = "Edit";
            ViewData["ButtonText"] = "Update Expense";
            return View("Form", expense);
        }

        // POST: /Expense/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Expense expense)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Edit Expense";
                ViewData["Action"] = "Edit";
                ViewData["ButtonText"] = "Update Expense";
                return View("Form", expense);
            }

            var existing = _context.Expenses.Find(expense.Id);
            if (existing == null) return NotFound();

            existing.Amount = expense.Amount;
            existing.Category = expense.Category;
            existing.Description = expense.Description;

            _context.SaveChanges();

            TempData["SuccessMessage"] = "Expense updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Expense/Delete/{id}
        public IActionResult Delete(int id)
        {
            var expense = _context.Expenses.Find(id);
            if (expense == null) return NotFound();

            return View(expense);
        }

        // POST: /Expense/Delete/{id}
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var expense = _context.Expenses.Find(id);
            if (expense == null) return NotFound();

            _context.Expenses.Remove(expense);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Expense deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
