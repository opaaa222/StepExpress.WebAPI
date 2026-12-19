using Microsoft.EntityFrameworkCore;
using StepExpress.Domain.Interfaces;
using StepExpress.Domain.Models.Entities;
using StepExpress.Infrastructure.Data;

namespace StepExpress.Infrastructure.Repositories
{
    public class RouteRepository : IRouteRepository
    {
        private readonly StepExpressDbContext _context;

        public RouteRepository(StepExpressDbContext context)
        {
            _context = context;
        }

        public async Task<ICollection<Route>> GetAllRoutesAsync()
        {
            return await _context.Routes
                .Include(r => r.Driver)
                .Include(r => r.Truck)
                .ToListAsync();
        }

        public async Task<ICollection<Route>> GetRoutesByDriverIdAsync(int driverId)
        {
            return await _context.Routes
                .Include(r => r.Driver)
                .Include(r => r.Truck)
                .Where(r => r.DriverId == driverId)
                .ToListAsync();
        }

        public async Task<Route?> GetRouteByIdAsync(int id)
        {
            return await _context.Routes
                .Include(r => r.Driver)
                .Include(r => r.Truck)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<bool> AnyUnfinishedRouteForDriverAsync(int driverId)
        {
            return await _context.Routes.AnyAsync(r => r.DriverId == driverId && !r.Completed);
        }

        public async Task CreateRouteAsync(Route route)
        {
            await _context.Routes.AddAsync(route);
        }

        public void UpdateRoute(Route route)
        {
            _context.Routes.Update(route);
        }

        public void DeleteRoute(Route route)
        {
            _context.Routes.Remove(route);
        }
    }
}