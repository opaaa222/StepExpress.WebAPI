using StepExpress.Domain.Models.Enums;

namespace StepExpress.Domain.Models.Entities
{
	public class User
	{
		public int Id { get; set; }
		public string Email { get; set; } = string.Empty;
		public string PasswordHash { get; set; } = string.Empty;
		public UserRole Role { get; set; }
		public bool IsActive { get; set; } = true;

		// Only for users with the Driver role: link to the Driver profile
		public int? DriverId { get; set; }
		public Driver? Driver { get; set; }
	}
}
