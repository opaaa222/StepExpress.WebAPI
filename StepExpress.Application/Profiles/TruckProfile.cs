using AutoMapper;
using StepExpress.Domain.Models.DTOs.TruckDTOs;
using StepExpress.Domain.Models.Entities;

namespace StepExpress.Application.Profiles
{
	public class TruckProfile : Profile
	{
		public TruckProfile()
		{
			CreateMap<Truck, TruckDto>().ReverseMap();
			CreateMap<CreateTruckDTO, Truck>();
			CreateMap<UpdateTruckDTO, Truck>();
		}
	}
}
