using System.ComponentModel.DataAnnotations;

namespace ExpenseManagementSystem.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Username is required")]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string PasswordHash { get; set; } // Will store hashed password


        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [MaxLength(200)]
        public string Address { get; set; }

        [Required(ErrorMessage = "Company is required")]
        [MaxLength(100)]
        public string Company { get; set; }

        [Required(ErrorMessage = "Please select your sex")]
        [RegularExpression("Male|Female|Other", ErrorMessage = "Invalid sex selection")]
        public string Sex { get; set; }
    }
}
