using System.Text.Json.Serialization;

namespace HotelBookingAPI.Models
{
     public class Booking
        {
            public int Id { get; set; }
            public string BookingReference { get; set; } = string.Empty;
            public int RoomId { get; set; }

        [JsonIgnore]
            public Room? Room { get; set; } 
            public string GuestName { get; set; } = string.Empty;
            public int NumberOfGuests { get; set; }
            public DateTime CheckIn { get; set; }
            public DateTime CheckOut { get; set; }
        }
    
}
