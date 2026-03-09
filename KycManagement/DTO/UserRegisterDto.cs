using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace KycManagement.DTO
{
    public class UserRegisterDto
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be 3 to 50 characters")]
        [RegularExpression(@"^[A-Za-z ]+$", ErrorMessage = "Name only letters and spaces allowed")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(150)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(20, MinimumLength = 6, ErrorMessage = "Password must be 6 to 20 characters")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Re-enter password is required")]
        [Compare("Password", ErrorMessage = "Password and Re-enter Password must match")]
        public string ReenterPassword { get; set; }
    }
}