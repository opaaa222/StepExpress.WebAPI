using StepExpress.Domain.Models.Entities;

namespace StepExpress.Domain.Interfaces
{
	public interface ITruckRepository
	{
		Task<ICollection<Truck>> GetAllTrucksAsync();
		Task<Truck?> GetTruckByIdAsync(int id);
		Task CreateTruckAsync(Truck truck);
		void UpdateTruck(Truck truck);
		void DeleteTruck(Truck truck);
	}
}
