using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Models.Constants;
using StepExpress.Domain.Models.DTOs.TruckDTOs;

namespace StepExpress.WebAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class TruckController : ControllerBase
    {
        private readonly ITruckService _truckService;

        public TruckController(ITruckService truckService)
        {
            _truckService = truckService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTrucks()
        {
            var trucks = await _truckService.GetAllTrucksAsync();
            return Ok(trucks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTruckById(int id)
        {
            var truck = await _truckService.GetTruckByIdAsync(id);
            if (truck == null)
            {
                return NotFound();
            }
            return Ok(truck);
        }

        [Authorize(Roles = AppRoles.Staff)]
        [HttpPost]
        public async Task<IActionResult> CreateTruck(CreateTruckDTO createTruckDTO)
        {
            await _truckService.CreateTruckAsync(createTruckDTO);
            return Created();
        }

        [Authorize(Roles = AppRoles.Staff)]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTruck(int id, [FromBody] UpdateTruckDTO updateTruckDTO)
        {
            try
            {
                await _truckService.UpdateTruckAsync(id, updateTruckDTO);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [Authorize(Roles = AppRoles.Staff)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTruck(int id)
        {
            try
            {
                await _truckService.DeleteTruckAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}