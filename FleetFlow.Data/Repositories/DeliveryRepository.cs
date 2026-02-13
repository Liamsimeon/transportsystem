using FleetFlow.Core.Interfaces;
using FleetFlow.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace FleetFlow.Data.Repositories
{
    public class DeliveryRepository : IDeliveryRepository
    {
        private readonly FleetDbContext _context;

        public DeliveryRepository(FleetDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Delivery>> GetAllAsync()
        {
            return await _context.Deliveries.ToListAsync();
        }

        public async Task AddAsync(Delivery delivery)
        {
            await _context.Deliveries.AddAsync(delivery);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsWithActiveDeliveriesAsync(int vehicleId)
        {
            return await _context.Deliveries.AnyAsync(d => d.VehicleId == vehicleId && d.Status != DeliveryStatus.Completed);
        }

        public async Task<Delivery?> GetByIdAsync(int id)
        {
            return await _context.Deliveries.FindAsync(id);
        }
    }
}
