using HotelBookingAPI.Models;
using HotelBookingAPI.Repositories;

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