using StepExpress.Domain.Models.DTOs.RouteDTOs;

namespace StepExpress.Application.Services.Interfaces
{
	public interface IRouteService
	{
		Task<ICollection<RouteDto>> GetAllRoutesAsync();
		Task<RouteDto?> GetRouteByIdAsync(int id);
		Task CreateRouteAsync(CreateRouteDTO createRouteDTO);
		Task UpdateRouteAsync(int id, UpdateRouteDTO updateRouteDTO);
		Task DeleteRouteAsync(int id);
	}
}
