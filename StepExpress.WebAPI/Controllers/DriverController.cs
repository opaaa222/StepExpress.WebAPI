using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Models.DTOs.DriverDTOs;

namespace StepExpress.WebAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class DriverController : ControllerBase
    {
        private readonly IDriverService _driverService;

        public DriverController(IDriverService driverService)
        {
            _driverService = driverService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDrivers()
        {
            var drivers = await _driverService.GetAllDriversAsync();
            return Ok(drivers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDriverById(int id)
        {
            var driver = await _driverService.GetDriverByIdAsync(id);
            if (driver == null)
            {
                return NotFound();
            }
            return Ok(driver);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateDriver(CreateDriverDTO createDriverDTO)
        {
            await _driverService.CreateDriverAsync(createDriverDTO);
            return Created();
        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        public async Task<IActionResult> UpdateDriver(
            [FromQuery] int id, [FromBody] UpdateDriverDTO updateDriverDTO)
        {
            try
            {
                await _driverService.UpdateDriverAsync(id, updateDriverDTO);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDriverFromRouteparams(
            int id, [FromBody] UpdateDriverDTO updateDriverDTO)
        {
            try
            {
                await _driverService.UpdateDriverAsync(id, updateDriverDTO);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDriver(int id)
        {
            try
            {
                await _driverService.DeleteDriverAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}