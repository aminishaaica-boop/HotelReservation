using AutoMapper;
using HotelReservation.Application.DTOs;
using HotelReservation.Domain.entities;

namespace HotelReservation.Application.Mapping
{
    
        public class MappingProfile : Profile
        {
            public MappingProfile()
            {
                CreateMap<User, UserDto>();
                CreateMap<Reservation, ReservationDto>().ReverseMap();
                CreateMap<Reservation, ReservationCreateDto>().ReverseMap();
            }
        }
    }