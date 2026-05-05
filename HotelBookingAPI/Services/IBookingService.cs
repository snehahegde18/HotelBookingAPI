using HotelBookingAPI.Models;

namespace HotelBookingAPI.Services
{
    public interface IBookingService
    {
        Task<Hotel?> FindHotelByNameAsync(string name);

        Task<List<Room>> GetAvailableRoomsAsync(int hotelId, DateTime checkIn, DateTime checkOut, int guests);
        Task<Booking> BookRoomAsync(Booking booking);
        Task<Booking?> GetBookingDetailsAsync(string reference);
        Task SeedAsync();
        Task ResetAsync();
    }
}
