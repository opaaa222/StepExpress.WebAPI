using StepExpress.Domain.Models.Entities;

namespace StepExpress.Domain.Interfaces
{
	public interface IDriverRepository
	{
		Task<ICollection<Driver>> GetAllDriversAsync();
		Task<Driver?> GetDriverByIdAsync(int id);
		Task CreateDriverAsync(Driver driver);
		void UpdateDriver(Driver driver);
		void DeleteDriver(Driver driver);
	}
}
