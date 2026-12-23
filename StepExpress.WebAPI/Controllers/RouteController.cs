using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Models.Constants;
using StepExpress.Domain.Models.DTOs.RouteDTOs;

namespace StepExpress.WebAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class RouteController : ControllerBase
    {
        private readonly IRouteService _routeService;

        public RouteController(IRouteService routeService)
        {
            _routeService = routeService;
        }

        private int? CurrentDriverId()
        {
            if (User.IsInRole(AppRoles.Admin) || User.IsInRole(AppRoles.Manager))
            {
                return null;
            }
            return int.TryParse(User.FindFirst("driverId")?.Value, out var id) ? id : 0;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRoutes()
        {
            var routes = await _routeService.GetAllRoutesAsync(CurrentDriverId());
            return Ok(routes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRouteById(int id)
        {
            var route = await _routeService.GetRouteByIdAsync(id, CurrentDriverId());
            if (route == null)
            {
                return NotFound();
            }
            return Ok(route);
        }

        [Authorize(Roles = AppRoles.Staff)]
        [HttpPost]
        public async Task<IActionResult> CreateRoute(CreateRouteDTO createRouteDTO)
        {
            try
            {
                await _routeService.CreateRouteAsync(createRouteDTO);
                return Created();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = AppRoles.Staff)]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoute(int id, [FromBody] UpdateRouteDTO updateRouteDTO)
        {
            try
            {
                await _routeService.UpdateRouteAsync(id, updateRouteDTO);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> CompleteRoute(int id)
        {
            try
            {
                await _routeService.CompleteRouteAsync(id, CurrentDriverId());
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = AppRoles.Staff)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoute(int id)
        {
            try
            {
                await _routeService.DeleteRouteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}