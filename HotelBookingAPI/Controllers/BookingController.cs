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

            if (request.CheckIn >= request.CheckOut)
                throw new ArgumentException(
                    "Check-in date must be before check-out date");

            if (request.NumberOfGuests <= 0)
                throw new ArgumentException(
                    "Number of guests must be at least 1");

            if (string.IsNullOrEmpty(request.GuestName))
                throw new ArgumentException(
                    "Guest name is required");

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

