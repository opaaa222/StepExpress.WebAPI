using AutoMapper;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Interfaces;
using StepExpress.Domain.Models.DTOs.TruckDTOs;
using StepExpress.Domain.Models.Entities;

namespace StepExpress.Application.Services.Implementatons
{
	public class TruckService : ITruckService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly ITruckRepository _truckRepository;

		public TruckService(
			IUnitOfWork unitOfWork,
			IMapper mapper,
			ITruckRepository truckRepository)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_truckRepository = truckRepository;
		}

		public async Task<ICollection<TruckDto>> GetAllTrucksAsync()
		{
			var trucks = await _truckRepository.GetAllTrucksAsync();
			return _mapper.Map<ICollection<TruckDto>>(trucks);
		}

		public async Task<TruckDto?> GetTruckByIdAsync(int id)
		{
			var truck = await _truckRepository.GetTruckByIdAsync(id);
			return _mapper.Map<TruckDto?>(truck);
		}

		public async Task CreateTruckAsync(CreateTruckDTO createTruckDTO)
		{
			var truck = _mapper.Map<Truck>(createTruckDTO);
			await _truckRepository.CreateTruckAsync(truck);
			await _unitOfWork.SaveChangesAsync();
		}

		public async Task UpdateTruckAsync(int id, UpdateTruckDTO updateTruckDTO)
		{
			var truck = await _truckRepository.GetTruckByIdAsync(id);
			if (truck == null)
			{
				throw new KeyNotFoundException("Truck not found");
			}
			_mapper.Map(updateTruckDTO, truck);
			_truckRepository.UpdateTruck(truck);
			await _unitOfWork.SaveChangesAsync();
		}

		public async Task DeleteTruckAsync(int id)
		{
			var truck = await _truckRepository.GetTruckByIdAsync(id);
			if (truck == null)
			{
				throw new KeyNotFoundException("Truck not found");
			}
			_truckRepository.DeleteTruck(truck);
			await _unitOfWork.SaveChangesAsync();
		}
	}
}
