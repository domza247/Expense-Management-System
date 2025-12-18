using ExpenseManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ExpenseManagementSystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Get current logged-in user ID
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized();
            }
            int userId = int.Parse(userIdClaim);

            // Fetch only user's income and expense
            decimal totalIncome = _context.Incomes
                .Where(i => i.UserId == userId)
                .Sum(i => (decimal?)i.Amount) ?? 0;

            decimal totalExpense = _context.Expenses
                .Where(e => e.UserId == userId)
                .Sum(e => (decimal?)e.Amount) ?? 0;

            decimal balance = totalIncome - totalExpense;

            // Monthly totals
            var monthlyIncome = new decimal[12];
            var monthlyExpense = new decimal[12];

            for (int month = 1; month <= 12; month++)
            {
                monthlyIncome[month - 1] = _context.Incomes
                    .Where(i => i.UserId == userId && i.Date.Month == month)
                    .Sum(i => (decimal?)i.Amount) ?? 0;

                monthlyExpense[month - 1] = _context.Expenses
                    .Where(e => e.UserId == userId && e.Date.Month == month)
                    .Sum(e => (decimal?)e.Amount) ?? 0;
            }

            // Pivot table: merge Income and Expenses by Category for the user
            var incomeByCategory = _context.Incomes
                .Where(i => i.UserId == userId)
                .GroupBy(i => i.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    TotalIncome = g.Sum(x => (decimal?)x.Amount) ?? 0,
                    TotalExpense = 0m
                });

            var expenseByCategory = _context.Expenses
                .Where(e => e.UserId == userId)
                .GroupBy(e => e.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    TotalIncome = 0m,
                    TotalExpense = g.Sum(x => (decimal?)x.Amount) ?? 0
                });

            var pivotData = incomeByCategory
                .Union(expenseByCategory)
                .GroupBy(x => x.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    TotalIncome = g.Sum(x => x.TotalIncome),
                    TotalExpense = g.Sum(x => x.TotalExpense),
                    Balance = g.Sum(x => x.TotalIncome) - g.Sum(x => x.TotalExpense)
                })
                .ToList<dynamic>();

            ViewBag.Income = totalIncome;
            ViewBag.Expense = totalExpense;
            ViewBag.Balance = balance;
            ViewBag.MonthlyIncome = monthlyIncome;
            ViewBag.MonthlyExpense = monthlyExpense;
            ViewBag.PivotData = pivotData;

            return View();
        }
    }
}
