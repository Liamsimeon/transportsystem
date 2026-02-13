using System.ComponentModel.DataAnnotations;

namespace FleetFlow.Core.Models
{
    public enum DriverStatus
    {
        Available,
        OnDuty,
        OffDuty
    }

    public class Driver
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public required string Name { get; set; }

        [Required]
        [StringLength(50)]
        public required string LicenseNumber { get; set; }

        [Required]
        public DriverStatus Status { get; set; }
    }
}
