namespace StepExpress.Domain.Models.DTOs.UserDTOs
{
	public class UserDto
	{
		public int Id { get; set; }
		public string Email { get; set; } = string.Empty;
		public string Role { get; set; } = string.Empty;
		public bool IsActive { get; set; }
		public int? DriverId { get; set; }
	}
}
