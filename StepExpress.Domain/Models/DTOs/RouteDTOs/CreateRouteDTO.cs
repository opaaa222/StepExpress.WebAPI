namespace StepExpress.Domain.Models.DTOs.RouteDTOs
{
	public class CreateRouteDTO
	{
		public string Origin { get; set; } = string.Empty;
		public string Destination { get; set; } = string.Empty;
		public double Distance { get; set; }
		public int DriverId { get; set; }
		public int TruckId { get; set; }
	}
}
