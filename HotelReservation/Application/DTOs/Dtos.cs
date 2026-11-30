namespace HotelReservation.Application.DTOs
{
        // ----- User -----
        public class UserCreateDto
        {
            public string Name { get; set; } = "";
            public string Password { get; set; } = "";
        }

        public class UserLoginDto
        {
            public string Name { get; set; } = "";
            public string Password { get; set; } = "";
        }

        public class UserDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
        }

        // ----- Reservation -----
        public class ReservationCreateDto
        {
            public string Name { get; set; } = "";
            public int RoomNumber { get; set; }
            public DateTime CheckInTime { get; set; }
            public DateTime CheckOutTime { get; set; }
        }

        public class ReservationDto : ReservationCreateDto
        {
            public int Id { get; set; }
        }
    }
