namespace StepExpress.Domain.Models.Entities
{
	public class Driver
	{
		public int Id { get; set; }
		public string FirstName { get; set; } = string.Empty;
		public string LastName { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;
		public bool IsActive { get; set; }

		public ICollection<Route> Routes { get; set; } = new List<Route>();
	}
}
