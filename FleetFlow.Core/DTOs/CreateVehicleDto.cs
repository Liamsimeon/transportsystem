using System.ComponentModel.DataAnnotations;

namespace FleetFlow.Core.DTOs
{
    public class CreateVehicleDto
    {
        [Required]
        public required string LicensePlate { get; set; }

        [Required]
        public required string Model { get; set; }

        [Required]
        public int Year { get; set; }
    }
}
