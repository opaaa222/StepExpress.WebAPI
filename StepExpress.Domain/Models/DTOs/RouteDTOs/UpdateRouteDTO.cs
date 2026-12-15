namespace StepExpress.Domain.Models.DTOs.RouteDTOs
{
	public class UpdateRouteDTO
	{
		public string Origin { get; set; } = string.Empty;
		public string Destination { get; set; } = string.Empty;
		public double Distance { get; set; }
		public bool Completed { get; set; }
	}
}
