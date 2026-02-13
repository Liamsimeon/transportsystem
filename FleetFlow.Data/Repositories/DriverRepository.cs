using FleetFlow.Core.Interfaces;
using FleetFlow.Core.Models;
using FleetFlow.Data;
using Microsoft.EntityFrameworkCore;

namespace FleetFlow.Data.Repositories
{
    public class DriverRepository : IDriverRepository
    {
        private readonly FleetDbContext _context;

        public DriverRepository(FleetDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Driver>> GetAllAsync()
        {
            return await _context.Drivers.ToListAsync();
        }

        public async Task<Driver?> GetByIdAsync(int id)
        {
            return await _context.Drivers.FindAsync(id);
        }

        public async Task AddAsync(Driver driver)
        {
            await _context.Drivers.AddAsync(driver);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Driver driver)
        {
            _context.Entry(driver).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Driver driver)
        {
            _context.Drivers.Remove(driver);
            await _context.SaveChangesAsync();
        }
    }
}
