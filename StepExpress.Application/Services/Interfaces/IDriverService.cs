using StepExpress.Domain.Models.DTOs.DriverDTOs;

namespace StepExpress.Application.Services.Interfaces
{
	public interface IDriverService
	{
		Task<ICollection<DriverDto>> GetAllDriversAsync();
		Task<DriverDto?> GetDriverByIdAsync(int id);
		Task CreateDriverAsync(CreateDriverDTO createDriverDTO);
		Task UpdateDriverAsync(int id, UpdateDriverDTO updateDriverDTO);
		Task DeleteDriverAsync(int id);
	}
}
