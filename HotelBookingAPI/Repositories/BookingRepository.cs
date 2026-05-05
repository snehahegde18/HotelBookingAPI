using HotelBookingAPI.Data;
using HotelBookingAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingAPI.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly HotelDbContext _context;

        public BookingRepository(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<Hotel?> FindHotelByNameAsync(string name)
        {
            return await _context.Hotels .Include(h => h.Rooms)
                .FirstOrDefaultAsync(h => h.Name.ToLower().Contains(name.ToLower()));
        }

        public async Task<List<Room>> GetAvailableRoomsAsync(int hotelId, DateTime checkIn,DateTime checkOut, int guests)
        {
            return await _context.Rooms
                .Include(r => r.Bookings)
                .Where(r => r.HotelId == hotelId
                    && r.Capacity >= guests
                    && !r.Bookings.Any(b =>
                        b.CheckIn < checkOut &&
                        b.CheckOut > checkIn))
                .ToListAsync();
        }

        public async Task<Booking> BookRoomAsync(Booking booking)
        {
            booking.BookingReference = Guid.NewGuid().ToString("N")[..8].ToUpper();
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            return booking;
        }

        public async Task<Booking?> GetBookingDetailsAsync(
            string reference)
        {
            return await _context.Bookings
                .Include(b => b.Room)
                .ThenInclude(r => r.Hotel)
                .FirstOrDefaultAsync(b =>
                    b.BookingReference == reference);
        }

        public async Task<Room?> GetRoomByIdAsync(int roomId)
        {
            return await _context.Rooms
                .Include(b=>b.Bookings)
                .FirstOrDefaultAsync(r => r.Id == roomId);
        }

        public async Task SeedAsync()
        {
            if (_context.Hotels.Any()) return;

            var hotel = new Hotel
            {
                Name = "Waracle",
                Address = "Glasgow Street, Scotland",
                Rooms = new List<Room>
                {
                    new Room { RoomNumber = "101",
                        Type = RoomType.Single, Capacity = 1 },
                    new Room { RoomNumber = "102",
                        Type = RoomType.Single, Capacity = 1 },
                    new Room { RoomNumber = "201",
                        Type = RoomType.Double, Capacity = 2 },
                    new Room { RoomNumber = "202",
                        Type = RoomType.Double, Capacity = 2 },
                    new Room { RoomNumber = "301",
                        Type = RoomType.Deluxe, Capacity = 4 },
                    new Room { RoomNumber = "302",
                        Type = RoomType.Deluxe, Capacity = 4 }
                }
            };

            _context.Hotels.Add(hotel);
            await _context.SaveChangesAsync();
        }

        public async Task ResetAsync()
        {
            _context.Bookings.RemoveRange(_context.Bookings);
            _context.Rooms.RemoveRange(_context.Rooms);
            _context.Hotels.RemoveRange(_context.Hotels);
            await _context.SaveChangesAsync();
        }
    }
}