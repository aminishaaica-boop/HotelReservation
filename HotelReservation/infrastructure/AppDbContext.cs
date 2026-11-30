using HotelReservation.Domain.entities;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.infrastructure
{
   
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
            {
            }

            public DbSet<User> Users { get; set; }
            public DbSet<Reservation> Reservations { get; set; }
        }
    }