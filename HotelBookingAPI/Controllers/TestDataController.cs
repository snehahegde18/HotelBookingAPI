using HotelBookingAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestDataController : ControllerBase
    {

        private readonly IBookingService _service;

        public TestDataController(IBookingService service)
        {
            _service = service;
        }

        [HttpPost("seed")]
        public async Task<IActionResult> Seed()
        {
            await _service.SeedAsync();
            return Ok("Database seeded successfully");
        }

        [HttpDelete("reset")]
        public async Task<IActionResult> Reset()
        {
            await _service.ResetAsync();
            return Ok("Database reset successfully");
        }
    }
}