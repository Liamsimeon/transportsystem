using System.Collections.Generic;
using System.Threading.Tasks;
using FleetFlow.Core.Models;

namespace FleetFlow.Core.Interfaces
{
    public interface IVehicleRepository
    {
        Task<IEnumerable<Vehicle>> GetAllAsync();
        Task<Vehicle?> GetByIdAsync(int id);
        Task<bool> ExistsByLicensePlateAsync(string licensePlate);
        Task AddAsync(Vehicle vehicle);
        Task UpdateAsync(Vehicle vehicle);
        Task DeleteAsync(Vehicle vehicle);
    }
}
