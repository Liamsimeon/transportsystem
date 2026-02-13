using System.ComponentModel.DataAnnotations;

namespace FleetFlow.Core.Models
{
    public class Delivery
    {
        public int Id { get; set; }

        [Required]
        public int VehicleId { get; set; }

        public required Vehicle Vehicle { get; set; }

        public DeliveryStatus Status { get; set; }
    }
}
