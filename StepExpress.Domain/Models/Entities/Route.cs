namespace StepExpress.Domain.Models.Entities
{
	public class Route
	{
		public int Id { get; set; }
		public string Origin { get; set; } = string.Empty;
		public string Destination { get; set; } = string.Empty;
		public double Distance { get; set; }
		public bool Completed { get; set; }

		public int DriverId { get; set; }        // foreign key
		public Driver Driver { get; set; } = null!;   // navigation property

		public int TruckId { get; set; }         // foreign key
		public Truck Truck { get; set; } = null!;     // navigation property
	}
}
