using System.ComponentModel.DataAnnotations;

namespace StepExpress.Domain.Models.DTOs.DriverDTOs
{
    public class UpdateDriverDTO
    {
        [Required(ErrorMessage = "First name is required")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Email format is not valid")]
        public string Email { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}