using FleetFlow.Core.Interfaces;
using FleetFlow.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace FleetFlow.Api.Controllers
{
    [ApiController]
    [Route("api/deliveries")]
    public class DeliveriesController : ControllerBase
    {
        private readonly IDeliveryRepository _deliveryRepository;

        public DeliveriesController(IDeliveryRepository deliveryRepository)
        {
            _deliveryRepository = deliveryRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetDeliveries()
        {   
            var deliveries = await _deliveryRepository.GetAllAsync();
            return Ok(deliveries);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDelivery(int id)
        {
            var delivery = await _deliveryRepository.GetByIdAsync(id);
            if (delivery == null)
            {
                return NotFound();
            }
            return Ok(delivery);
        }

        [HttpPost]
        public async Task<IActionResult> AddDelivery(Delivery delivery)
        {
            await _deliveryRepository.AddAsync(delivery);
            return CreatedAtAction(nameof(GetDelivery), new { id = delivery.Id }, delivery);
        }
    }
}
