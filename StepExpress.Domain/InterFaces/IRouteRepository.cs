using StepExpress.Domain.Models.Entities;

namespace StepExpress.Domain.Interfaces
{
	public interface IRouteRepository
	{
		Task<ICollection<Route>> GetAllRoutesAsync();
		Task<Route?> GetRouteByIdAsync(int id);
		Task CreateRouteAsync(Route route);
		void UpdateRoute(Route route);
		void DeleteRoute(Route route);
	}
}
