using StepExpress.Domain.Models.Enums;

namespace StepExpress.Domain.Models.DTOs.UserDTOs
{
	public class CreateUserDTO
	{
		public string Email { get; set; } = string.Empty;
		public string Password { get; set; } = string.Empty;
		public UserRole Role { get; set; }

		// Required when Role is Driver
		public int? DriverId { get; set; }
	}
}
