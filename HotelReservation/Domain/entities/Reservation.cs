namespace HotelReservation.Domain.entities
{
   
        public class Reservation
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public int RoomNumber { get; set; }
            public DateTime CheckInTime { get; set; }
            public DateTime CheckOutTime { get; set; }
        }
    }

