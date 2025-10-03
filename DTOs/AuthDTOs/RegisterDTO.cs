using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.AuthDTOs
{
    public class RegisterDTO
    {
        [Required(ErrorMessage = "Display Name is required.")]
        [StringLength(50, MinimumLength = 3,
         ErrorMessage = "Display Name must be between 3 and 50 characters.")]
        public string DisplayName { get; set; } = null!;

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(30, MinimumLength = 3,
            ErrorMessage = "Username must be between 3 and 30 characters.")]
        public string UserName { get; set; } = null!;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6,
            ErrorMessage = "Password must be at least 6 characters long.")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Role is required.")]
        public Role Role { get; set; }


    }
}
