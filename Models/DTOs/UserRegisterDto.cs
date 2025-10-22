using System;
using System.ComponentModel.DataAnnotations;

namespace WebAppBackend.Models.DTOs
{
    public class UserRegisterDto
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Date of Birth is required")]
        public DateTime DOB { get; set; }

        [Required(ErrorMessage = "Designation is required")]
        [RegularExpression("^(Student|Teacher)$", ErrorMessage = "Designation must be either 'Student' or 'Teacher'")]
        public string Designation { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; }
    }
}
