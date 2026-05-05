using HotelBookingAPI.Models;
using HotelBookingAPI.Repositories;
using System.Collections;

namespace HotelBookingAPI.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _repository;

        public BookingService(IBookingRepository repository)
        {
            _repository = repository;
        }

        public async Task<Hotel?> FindHotelByNameAsync(string name)
        {
            return await _repository.FindHotelByNameAsync(name);
        }

        public async Task<List<Room>> GetAvailableRoomsAsync(int hotelId, DateTime checkIn,DateTime checkOut, int guests)
        {
            return await _repository.GetAvailableRoomsAsync(hotelId, checkIn, checkOut, guests);
        }

        public async Task<Booking> BookRoomAsync(Booking booking)
        {
                      var room = await _repository.GetRoomByIdAsync(booking.RoomId);

            if (room == null)
                throw new KeyNotFoundException(
                    $"Room {booking.RoomId} not found");

            if (booking.NumberOfGuests > room.Capacity)
                throw new ArgumentException(
                    $"Room capacity is {room.Capacity} but " +
                    $"{booking.NumberOfGuests} guests requested");

            bool overlap = room.Bookings.Any(b =>
          !(b.CheckOut   <= booking.CheckIn || b.CheckIn >= booking.CheckOut));

            if (overlap)
                throw new Exception("Room already booked");


            return await _repository.BookRoomAsync(booking);
        }

        public async Task<Booking?> GetBookingDetailsAsync(string reference)
        {
            return await _repository.GetBookingDetailsAsync(reference);
        }

        public async Task SeedAsync()
        {
            await _repository.SeedAsync();
        }

        public async Task ResetAsync()
        {
            await _repository.ResetAsync();
        }
    }
}