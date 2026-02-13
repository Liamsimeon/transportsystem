using System.Collections.Generic;
using System.Threading.Tasks;
using FleetFlow.Core.Models;

namespace FleetFlow.Core.Interfaces
{
    public interface IDeliveryRepository
    {
        Task<IEnumerable<Delivery>> GetAllAsync();
        Task AddAsync(Delivery delivery);
        Task<bool> ExistsWithActiveDeliveriesAsync(int vehicleId);
        Task<Delivery?> GetByIdAsync(int id);
    }
}
