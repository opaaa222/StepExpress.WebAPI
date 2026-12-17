using AutoMapper;
using StepExpress.Domain.Models.DTOs.RouteDTOs;
using StepExpress.Domain.Models.Entities;

namespace StepExpress.Application.Profiles
{
    public class RouteProfile : Profile
    {
        public RouteProfile()
        {
            CreateMap<Route, RouteDto>()
                .ForMember(d => d.DriverName,
                    o => o.MapFrom(s => s.Driver == null
                        ? "Deleted driver"
                        : s.Driver.FirstName + " " + s.Driver.LastName))
                .ForMember(d => d.TruckName,
                    o => o.MapFrom(s => s.Truck.Make + " " + s.Truck.Model));

            CreateMap<CreateRouteDTO, Route>();
            CreateMap<UpdateRouteDTO, Route>();
        }
    }
}