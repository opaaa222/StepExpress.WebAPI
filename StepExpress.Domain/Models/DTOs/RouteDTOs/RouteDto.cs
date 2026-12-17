namespace StepExpress.Domain.Models.DTOs.RouteDTOs
{
    public class RouteDto
    {
        public int Id { get; set; }
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public double Distance { get; set; }
        public bool Completed { get; set; }
        public int? DriverId { get; set; }
        public string DriverName { get; set; } = string.Empty;
        public int TruckId { get; set; }
        public string TruckName { get; set; } = string.Empty;
    }
}