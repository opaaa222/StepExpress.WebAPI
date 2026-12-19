using StepExpress.Domain.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace StepExpress.Domain.Models.DTOs.UserDTOs
{
    public class CreateUserDTO
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Email format is not valid")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
        public string Password { get; set; } = string.Empty;

        public UserRole Role { get; set; }

        public int? DriverId { get; set; }
    }
}