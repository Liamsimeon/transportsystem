using FleetFlow.Core.Models;

namespace FleetFlow.Core.DTOs
{
    public class VehicleDto
    {
        public int Id { get; set; }
        public required string LicensePlate { get; set; }
        public required string Model { get; set; }
        public int Year { get; set; }
        public VehicleStatus Status { get; set; }
    }
}
