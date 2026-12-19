using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Interfaces;
using StepExpress.Domain.Models.DTOs.AuthDTOs;
using StepExpress.Domain.Models.Entities;
using StepExpress.Domain.Models.Enums;

namespace StepExpress.Application.Services.Implementatons
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserRepository _userRepository;
        private readonly IDriverRepository _driverRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(
            IUnitOfWork unitOfWork,
            IUserRepository userRepository,
            IDriverRepository driverRepository,
            IPasswordHasher passwordHasher,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _driverRepository = driverRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDTO loginDTO)
        {
            var email = loginDTO.Email.Trim().ToLowerInvariant();
            var user = await _userRepository.GetUserByEmailAsync(email);

            if (user == null
                || !user.IsActive
                || !_passwordHasher.Verify(loginDTO.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Invalid email or password");
            }

            if (user.DriverId.HasValue)
            {
                var driver = await _driverRepository.GetDriverByIdAsync(user.DriverId.Value);
                if (driver == null || !driver.IsActive)
                {
                    throw new UnauthorizedAccessException(
                        "Your driver account is inactive. Contact an administrator.");
                }
            }

            return BuildResponse(user);
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDTO registerDTO)
        {
            var email = registerDTO.Email.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(registerDTO.FirstName)
                || string.IsNullOrWhiteSpace(registerDTO.LastName)
                || string.IsNullOrWhiteSpace(email))
            {
                throw new InvalidOperationException("First name, last name and email are required");
            }

            if (registerDTO.Password.Length < 8)
            {
                throw new InvalidOperationException("Password must be at least 8 characters");
            }

            if (await _userRepository.GetUserByEmailAsync(email) != null)
            {
                throw new InvalidOperationException("Email is already used");
            }

            var driver = new Driver
            {
                FirstName = registerDTO.FirstName.Trim(),
                LastName = registerDTO.LastName.Trim(),
                Email = email,
                IsActive = true
            };

            var user = new User
            {
                Email = email,
                PasswordHash = _passwordHasher.Hash(registerDTO.Password),
                Role = UserRole.Driver,
                IsActive = true,
                Driver = driver 
            };

            await _userRepository.CreateUserAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return BuildResponse(user);
        }

        private AuthResponseDto BuildResponse(User user)
        {
            return new AuthResponseDto
            {
                Token = _jwtTokenGenerator.GenerateToken(user),
                Email = user.Email,
                Role = user.Role.ToString()
            };
        }
    }
}