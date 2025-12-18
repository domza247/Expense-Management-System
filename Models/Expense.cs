using System;
using System.ComponentModel.DataAnnotations;

namespace ExpenseManagementSystem.Models
{
    public class Expense
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public string Category { get; set; }

        public string Description { get; set; }

        public DateTime Date { get; set; }

        public int UserId { get; set; } // For multi-user support
    }
}
