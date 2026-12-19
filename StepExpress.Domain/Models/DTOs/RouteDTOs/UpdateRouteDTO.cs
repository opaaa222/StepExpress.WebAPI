using System.ComponentModel.DataAnnotations;

namespace StepExpress.Domain.Models.DTOs.RouteDTOs
{
    public class UpdateRouteDTO
    {
        [Required(ErrorMessage = "Origin is required")]
        public string Origin { get; set; } = string.Empty;

        [Required(ErrorMessage = "Destination is required")]
        public string Destination { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue, ErrorMessage = "Distance must be greater than 0")]
        public double Distance { get; set; }

        public bool Completed { get; set; }
    }
}