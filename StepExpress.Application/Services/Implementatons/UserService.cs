using AutoMapper;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Interfaces;
using StepExpress.Domain.Models.DTOs.UserDTOs;
using StepExpress.Domain.Models.Entities;
using StepExpress.Domain.Models.Enums;

namespace StepExpress.Application.Services.Implementatons
{
	public class UserService : IUserService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IUserRepository _userRepository;
		private readonly IDriverRepository _driverRepository;
		private readonly IPasswordHasher _passwordHasher;

		public UserService(
			IUnitOfWork unitOfWork,
			IMapper mapper,
			IUserRepository userRepository,
			IDriverRepository driverRepository,
			IPasswordHasher passwordHasher)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_userRepository = userRepository;
			_driverRepository = driverRepository;
			_passwordHasher = passwordHasher;
		}

		public async Task<ICollection<UserDto>> GetAllUsersAsync()
		{
			var users = await _userRepository.GetAllUsersAsync();
			return _mapper.Map<ICollection<UserDto>>(users);
		}

		public async Task CreateUserAsync(CreateUserDTO createUserDTO)
		{
			var email = createUserDTO.Email.Trim().ToLowerInvariant();

			if (await _userRepository.GetUserByEmailAsync(email) != null)
			{
				throw new InvalidOperationException("Email is already used");
			}

			if (createUserDTO.Password.Length < 8)
			{
				throw new InvalidOperationException("Password must be at least 8 characters");
			}

			int? driverId = null;
			if (createUserDTO.Role == UserRole.Driver)
			{
				if (createUserDTO.DriverId == null)
				{
					throw new InvalidOperationException("DriverId is required for the Driver role");
				}

				var driver = await _driverRepository.GetDriverByIdAsync(createUserDTO.DriverId.Value);
				if (driver == null)
				{
					throw new KeyNotFoundException("Driver not found");
				}
				driverId = driver.Id;
			}

			var user = new User
			{
				Email = email,
				PasswordHash = _passwordHasher.Hash(createUserDTO.Password),
				Role = createUserDTO.Role,
				IsActive = true,
				DriverId = driverId
			};

			await _userRepository.CreateUserAsync(user);
			await _unitOfWork.SaveChangesAsync();
		}
	}
}
