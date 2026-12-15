using AutoMapper;
using StepExpress.Domain.Models.DTOs.DriverDTOs;
using StepExpress.Domain.Models.Entities;

namespace StepExpress.Application.Profiles
{
	public class DriverProfile : Profile
	{
		public DriverProfile()
		{
			CreateMap<Driver, DriverDto>().ReverseMap();
			CreateMap<CreateDriverDTO, Driver>().ReverseMap();
			CreateMap<UpdateDriverDTO, Driver>().ReverseMap();
		}
	}
}
