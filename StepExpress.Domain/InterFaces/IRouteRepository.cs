using StepExpress.Domain.Models.Entities;

namespace StepExpress.Domain.Interfaces
{
    public interface IRouteRepository
    {
        Task<ICollection<Route>> GetAllRoutesAsync();
        Task<ICollection<Route>> GetRoutesByDriverIdAsync(int driverId);
        Task<Route?> GetRouteByIdAsync(int id);
        Task<bool> AnyUnfinishedRouteForDriverAsync(int driverId);
        Task CreateRouteAsync(Route route);
        void UpdateRoute(Route route);
        void DeleteRoute(Route route);
    }
}