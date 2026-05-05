using HotelBookingAPI.Models;

namespace HotelBookingAPI.Repositories
{
    public interface IBookingRepository
    {
        Task<Hotel?> FindHotelByNameAsync(string name);
        Task<List<Room>> GetAvailableRoomsAsync(int hotelId, DateTime checkIn, DateTime checkOut, int guests);
        Task<Booking> BookRoomAsync(Booking booking);
        Task<Booking?> GetBookingDetailsAsync(string reference);
        Task<Room?> GetRoomByIdAsync(int roomId);
        Task SeedAsync();
        Task ResetAsync();
    }
}
