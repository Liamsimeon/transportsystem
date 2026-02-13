using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FleetFlow.Core.Models
{
    public class Vehicle
    {
        public int Id { get; set; }

        [Required]
        public required string Model { get; set; }

        [Required]
        public required string LicensePlate { get; set; }

        [Required]
        public int Year { get; set; }

        public VehicleStatus Status { get; set; }

        public ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
    }
}
