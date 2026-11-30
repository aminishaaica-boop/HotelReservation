using AutoMapper;
using HotelReservation.Application.DTOs;
using HotelReservation.Domain.entities;
using HotelReservation.infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelReservation.Controllers
{ 
        [Route("api/[controller]")]
        [ApiController]
        [Authorize]                      // all actions need a token
        public class ReservationController : ControllerBase
        {
            private readonly AppDbContext dbcontext;
            private readonly IMapper mapper;

            public ReservationController(AppDbContext dbcontext, IMapper mapper)
            {
                this.dbcontext = dbcontext;
                this.mapper = mapper;
            }

            // GET api/reservation
            [HttpGet]
            public IActionResult GetAll()
            {
                try
                {
                    var list = dbcontext.Reservations.ToList();
                    return Ok(mapper.Map<List<ReservationDto>>(list));
                }
                catch (Exception ex)
                {
                    return StatusCode(500, ex.Message);
                }
            }

            // GET api/reservation/5
            [HttpGet("{id}")]
            public IActionResult GetById(int id)
            {
                try
                {
                    var data = dbcontext.Reservations.Find(id);

                    if (data == null)
                    {
                        return NotFound();
                    }

                    return Ok(mapper.Map<ReservationDto>(data));
                }
                catch (Exception ex)
                {
                    return StatusCode(500, ex.Message);
                }
            }

            // POST api/reservation
            [HttpPost]
            public IActionResult Add(ReservationCreateDto dto)
            {
                try
                {
                    var data = mapper.Map<Reservation>(dto);
                    dbcontext.Reservations.Add(data);
                    dbcontext.SaveChanges();

                    return Ok(mapper.Map<ReservationDto>(data));
                }
                catch (Exception ex)
                {
                    return StatusCode(500, ex.Message);
                }
            }

            // PUT api/reservation/5
            [HttpPut("{id}")]
            public IActionResult Update(int id, ReservationCreateDto dto)
            {
                try
                {
                    var data = dbcontext.Reservations.Find(id);

                    if (data == null)
                    {
                        return NotFound();
                    }

                    mapper.Map(dto, data);
                    dbcontext.SaveChanges();

                    return Ok(mapper.Map<ReservationDto>(data));
                }
                catch (Exception ex)
                {
                    return StatusCode(500, ex.Message);
                }
            }

            // DELETE api/reservation/5
            [HttpDelete("{id}")]
            public IActionResult Delete(int id)
            {
                try
                {
                    var data = dbcontext.Reservations.Find(id);

                    if (data == null)
                    {
                        return NotFound();
                    }

                    dbcontext.Reservations.Remove(data);
                    dbcontext.SaveChanges();

                    return Ok("Reservation deleted successfully");
                }
                catch (Exception ex)
                {
                    return StatusCode(500, ex.Message);
                }
            }
        }
    }

