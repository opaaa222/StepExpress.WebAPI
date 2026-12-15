using StepExpress.Domain.Models.DTOs.UserDTOs;

namespace StepExpress.Application.Services.Interfaces
{
	public interface IUserService
	{
		Task<ICollection<UserDto>> GetAllUsersAsync();
		Task CreateUserAsync(CreateUserDTO createUserDTO);
	}
}
