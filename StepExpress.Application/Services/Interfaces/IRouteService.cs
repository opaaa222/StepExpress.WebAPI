using StepExpress.Domain.Models.DTOs.RouteDTOs;

namespace StepExpress.Application.Services.Interfaces
{
    public interface IRouteService
    {
        Task<ICollection<RouteDto>> GetAllRoutesAsync(int? driverId = null);
        Task<RouteDto?> GetRouteByIdAsync(int id, int? driverId = null);
        Task CreateRouteAsync(CreateRouteDTO createRouteDTO);
        Task UpdateRouteAsync(int id, UpdateRouteDTO updateRouteDTO);
        Task CompleteRouteAsync(int id, int? driverId = null);
        Task DeleteRouteAsync(int id);
    }
}