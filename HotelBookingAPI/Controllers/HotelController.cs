using HotelBookingAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelController : ControllerBase
    {
        private readonly IBookingService _service;

        public HotelController(IBookingService service)
        {
            _service = service;
        }

        [HttpGet("search")]
        public async Task<IActionResult> FindHotel([FromQuery] string name)
        {
            var hotel = await _service.FindHotelByNameAsync(name);
            if (hotel == null)
                return NotFound("Hotel not found");
            return Ok(hotel);
        }

        [HttpGet("{hotelId}/available-rooms")]
        public async Task<IActionResult> GetAvailableRooms(
            int hotelId,
            [FromQuery] DateTime checkIn,
            [FromQuery] DateTime checkOut,
            [FromQuery] int numberOfGuests)
        {
            var rooms = await _service.GetAvailableRoomsAsync(hotelId, checkIn, checkOut, numberOfGuests);
            if (!rooms.Any())
                return NotFound("No rooms available");
            return Ok(rooms);
        }
    }
}

