using System.ComponentModel.DataAnnotations;

namespace StepExpress.Domain.Models.DTOs.TruckDTOs
{
    public class CreateTruckDTO
    {
        [Required(ErrorMessage = "Make is required")]
        public string Make { get; set; } = string.Empty;

        [Required(ErrorMessage = "Model is required")]
        public string Model { get; set; } = string.Empty;

        [Range(1900, 2100, ErrorMessage = "Year must be between 1900 and 2100")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Serial number is required")]
        public string SerialNumber { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue, ErrorMessage = "Gross weight must be greater than 0")]
        public double GrossWaight { get; set; }

        public bool IsAvailable { get; set; }
    }
}