using StepExpress.Domain.Models.DTOs.TruckDTOs;

namespace StepExpress.Application.Services.Interfaces
{
	public interface ITruckService
	{
		Task<ICollection<TruckDto>> GetAllTrucksAsync();
		Task<TruckDto?> GetTruckByIdAsync(int id);
		Task CreateTruckAsync(CreateTruckDTO createTruckDTO);
		Task UpdateTruckAsync(int id, UpdateTruckDTO updateTruckDTO);
		Task DeleteTruckAsync(int id);
	}
}
