using AutoMapper;
using StepExpress.Domain.Models.DTOs.UserDTOs;
using StepExpress.Domain.Models.Entities;


namespace StepExpress.Application.Profiles
{
	public class UserProfile : Profile
	{
		public UserProfile()
		{
			CreateMap<User, UserDto>();
		}
	}
}
