using System;
using System.ComponentModel.DataAnnotations;

namespace ExpenseManagementSystem.Models
{
    public class Income
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public string Category { get; set; }

        public string Description { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;
    }
}
