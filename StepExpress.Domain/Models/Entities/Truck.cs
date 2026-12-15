namespace StepExpress.Domain.Models.Entities
{
	public class Truck
	{
		public int Id { get; set; }
		public string Make { get; set; } = string.Empty;
		public string Model { get; set; } = string.Empty;
		public int Year { get; set; }
		public string SerialNumber { get; set; } = string.Empty;
		public double GrossWaight { get; set; }
		public bool IsAvailable { get; set; }

		public ICollection<Route> Routes { get; set; } = new List<Route>();
	}
}
