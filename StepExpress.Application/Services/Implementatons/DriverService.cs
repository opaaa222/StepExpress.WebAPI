using AutoMapper;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Interfaces;
using StepExpress.Domain.Models.DTOs.DriverDTOs;
using StepExpress.Domain.Models.Entities;

namespace StepExpress.Application.Services.Implementatons
{
    public class DriverService : IDriverService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IDriverRepository _driverRepository;
        private readonly IUserRepository _userRepository;
        private readonly IRouteRepository _routeRepository;

        public DriverService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IDriverRepository driverRepository,
            IUserRepository userRepository,
            IRouteRepository routeRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _driverRepository = driverRepository;
            _userRepository = userRepository;
            _routeRepository = routeRepository;
        }

        public async Task<ICollection<DriverDto>> GetAllDriversAsync()
        {
            var drivers = await _driverRepository.GetAllDriversAsync();
            return _mapper.Map<ICollection<DriverDto>>(drivers);
        }

        public async Task<DriverDto?> GetDriverByIdAsync(int id)
        {
            var driver = await _driverRepository.GetDriverByIdAsync(id);
            return _mapper.Map<DriverDto?>(driver);
        }

        public async Task CreateDriverAsync(CreateDriverDTO createDriverDTO)
        {
            var driver = _mapper.Map<Driver>(createDriverDTO);
            await _driverRepository.CreateDriverAsync(driver);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateDriverAsync(int id, UpdateDriverDTO updateDriverDTO)
        {
            var driver = await _driverRepository.GetDriverByIdAsync(id);
            if (driver == null)
            {
                throw new KeyNotFoundException("Driver not found");
            }
            _mapper.Map(updateDriverDTO, driver);
            _driverRepository.UpdateDriver(driver);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteDriverAsync(int id)
        {
            var driver = await _driverRepository.GetDriverByIdAsync(id);
            if (driver == null)
            {
                throw new KeyNotFoundException("Driver not found");
            }

            if (driver.IsActive)
            {
                throw new InvalidOperationException(
                    "An active driver cannot be deleted. Set the driver to inactive first.");
            }

            if (await _routeRepository.AnyUnfinishedRouteForDriverAsync(id))
            {
                throw new InvalidOperationException(
                    "This driver has unfinished routes. Complete or delete them first.");
            }

            var user = await _userRepository.GetUserByDriverIdAsync(id);
            if (user != null)
            {
                _userRepository.DeleteUser(user);
            }

            _driverRepository.DeleteDriver(driver);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}