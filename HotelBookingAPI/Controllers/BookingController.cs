using HotelBookingAPI.Models;
using HotelBookingAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
          
            private readonly IBookingService _service;

            public BookingController(IBookingService service)
            {
                _service = service;
            }

            [HttpPost]
            public async Task<IActionResult> BookRoom([FromBody] Booking request)
            {
                var booking = await _service.BookRoomAsync(request);
                return CreatedAtAction(
                    nameof(GetBooking),
                    new { reference = booking.BookingReference },
                    booking);
            }

            [HttpGet("{reference}")]
            public async Task<IActionResult> GetBooking(string reference)
            {
                var booking = await _service.GetBookingDetailsAsync(reference);
                if (booking == null)
                    return NotFound("Booking not found");
                return Ok(booking);
            }
        }
    }

