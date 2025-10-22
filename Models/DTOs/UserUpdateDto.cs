using System;
using System.ComponentModel.DataAnnotations;

namespace WebAppBackend.Models.DTOs
{
    public class UserUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        public DateTime DOB { get; set; }

        [Required]
        [RegularExpression("^(Student|Teacher)$", ErrorMessage = "Designation must be either 'Student' or 'Teacher'")]
        public string Designation { get; set; }
    }
}
