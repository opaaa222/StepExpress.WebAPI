using AutoMapper;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Interfaces;
using StepExpress.Domain.Models.DTOs.RouteDTOs;
using StepExpress.Domain.Models.Entities;

namespace StepExpress.Application.Services.Implementatons
{
    public class RouteService : IRouteService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRouteRepository _routeRepository;
        private readonly IDriverRepository _driverRepository;
        private readonly ITruckRepository _truckRepository;

        public RouteService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IRouteRepository routeRepository,
            IDriverRepository driverRepository,
            ITruckRepository truckRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _routeRepository = routeRepository;
            _driverRepository = driverRepository;
            _truckRepository = truckRepository;
        }

        public async Task<ICollection<RouteDto>> GetAllRoutesAsync(int? driverId = null)
        {
            var routes = driverId.HasValue
                ? await _routeRepository.GetRoutesByDriverIdAsync(driverId.Value)
                : await _routeRepository.GetAllRoutesAsync();

            return _mapper.Map<ICollection<RouteDto>>(routes);
        }

        public async Task<RouteDto?> GetRouteByIdAsync(int id, int? driverId = null)
        {
            var route = await _routeRepository.GetRouteByIdAsync(id);

            if (route != null && driverId.HasValue && route.DriverId != driverId)
            {
                route = null;
            }

            return _mapper.Map<RouteDto?>(route);
        }

        public async Task CreateRouteAsync(CreateRouteDTO createRouteDTO)
        {
            var driver = await _driverRepository.GetDriverByIdAsync(createRouteDTO.DriverId);
            if (driver == null)
            {
                throw new KeyNotFoundException("Driver not found");
            }
            if (!driver.IsActive)
            {
                throw new InvalidOperationException("Driver is not active");
            }

            var truck = await _truckRepository.GetTruckByIdAsync(createRouteDTO.TruckId);
            if (truck == null)
            {
                throw new KeyNotFoundException("Truck not found");
            }
            if (!truck.IsAvailable)
            {
                throw new InvalidOperationException("Truck is not available");
            }

            var route = _mapper.Map<Route>(createRouteDTO);
            route.Completed = false;

          truck.IsAvailable = false;

            await _routeRepository.CreateRouteAsync(route);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateRouteAsync(int id, UpdateRouteDTO updateRouteDTO)
        {
           var route = await _routeRepository.GetRouteByIdAsync(id);
            if (route == null)
            {
                throw new KeyNotFoundException("Route not found");
            }

            var wasCompleted = route.Completed;
            _mapper.Map(updateRouteDTO, route);

            if (!wasCompleted && route.Completed)
            {
                route.Truck.IsAvailable = true;
            }

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task CompleteRouteAsync(int id, int? driverId = null)
        {
            var route = await _routeRepository.GetRouteByIdAsync(id);

            if (route == null || (driverId.HasValue && route.DriverId != driverId))
            {
                throw new KeyNotFoundException("Route not found");
            }

            if (route.Completed)
            {
                throw new InvalidOperationException("Route is already completed");
            }

            route.Completed = true;
            route.Truck.IsAvailable = true;   

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteRouteAsync(int id)
        {
            var route = await _routeRepository.GetRouteByIdAsync(id);
            if (route == null)
            {
                throw new KeyNotFoundException("Route not found");
            }

            if (!route.Completed)
            {
                route.Truck.IsAvailable = true;
            }

            _routeRepository.DeleteRoute(route);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}