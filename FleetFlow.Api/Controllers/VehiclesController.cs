using FleetFlow.Core.DTOs;
using FleetFlow.Core.Interfaces;
using FleetFlow.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace FleetFlow.Api.Controllers
{
    [ApiController]
    [Route("api/vehicles")]
    [Produces("application/json")]
    public class VehiclesController(IVehicleRepository vehicleRepository, IDeliveryRepository deliveryRepository) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VehicleDto>>> GetVehicles()
        {
            var vehicles = await vehicleRepository.GetAllAsync();
            var vehicleDtos = vehicles.Select(v => new VehicleDto
            {
                Id = v.Id,
                LicensePlate = v.LicensePlate,
                Model = v.Model,
                Year = v.Year,
                Status = v.Status
            });
            return Ok(vehicleDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<VehicleDto>> GetVehicle(int id)
        {
            var vehicle = await vehicleRepository.GetByIdAsync(id);

            if (vehicle == null)
            {
                return NotFound($"Vehicle with ID {id} not found");
            }

            var vehicleDto = new VehicleDto
            {
                Id = vehicle.Id,
                LicensePlate = vehicle.LicensePlate,
                Model = vehicle.Model,
                Year = vehicle.Year,
                Status = vehicle.Status
            };

            return Ok(vehicleDto);
        }

        [HttpPost]
        public async Task<ActionResult<VehicleDto>> AddVehicle([FromBody] CreateVehicleDto createDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (await vehicleRepository.ExistsByLicensePlateAsync(createDto.LicensePlate))
            {
                return Conflict($"Vehicle with license plate {createDto.LicensePlate} already exists");
            }

            var vehicle = new Vehicle
            {
                LicensePlate = createDto.LicensePlate,
                Model = createDto.Model,
                Year = createDto.Year,
                Status = VehicleStatus.Available
            };

            await vehicleRepository.AddAsync(vehicle);

            var vehicleDto = new VehicleDto
            {
                Id = vehicle.Id,
                LicensePlate = vehicle.LicensePlate,
                Model = vehicle.Model,
                Year = vehicle.Year,
                Status = vehicle.Status
            };

            return CreatedAtAction(nameof(GetVehicle), new { id = vehicle.Id }, vehicleDto);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateVehicleStatus(int id, [FromBody] VehicleStatus newStatus)
        {
            var vehicle = await vehicleRepository.GetByIdAsync(id);
            if (vehicle == null)
            {
                return NotFound($"Vehicle with ID {id} not found");
            }

            vehicle.Status = newStatus;
            await vehicleRepository.UpdateAsync(vehicle);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVehicle(int id)
        {
            var vehicle = await vehicleRepository.GetByIdAsync(id);
            if (vehicle == null)
            {
                return NotFound($"Vehicle with ID {id} not found");
            }

            if (await deliveryRepository.ExistsWithActiveDeliveriesAsync(id))
            {
                return BadRequest("Cannot delete vehicle with active deliveries");
            }

            await vehicleRepository.DeleteAsync(vehicle);

            return NoContent();
        }
    }
}
