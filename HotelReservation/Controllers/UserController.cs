using AutoMapper;
using HotelReservation.Application.DTOs;
using HotelReservation.Domain.entities;
using HotelReservation.infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HotelReservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
               // everything here needs a token unless marked AllowAnonymous
        
        {
            private readonly AppDbContext dbcontext;
            private readonly IMapper mapper;
            private readonly IConfiguration config;
            private readonly PasswordHasher<User> _hasher = new PasswordHasher<User>();

            public UserController(AppDbContext dbcontext, IMapper mapper, IConfiguration config)
            {
                this.dbcontext = dbcontext;
                this.mapper = mapper;
                this.config = config;
            }

            // POST api/user/register   (first time, no token needed)
            [AllowAnonymous]
            [HttpPost("register")]
            public IActionResult Register(UserCreateDto dto)
            {
                try
                {
                    if (dbcontext.Users.Any(x => x.Name == dto.Name))
                    {
                        return BadRequest("User already exists");
                    }

                    var user = new User { Name = dto.Name };
                    user.PasswordHash = _hasher.HashPassword(user, dto.Password);

                    dbcontext.Users.Add(user);
                    dbcontext.SaveChanges();

                    return Ok(mapper.Map<UserDto>(user));
                }
                catch (Exception ex)
                {
                    return StatusCode(500, ex.Message);
                }
            }

            // POST api/user/login   (no token needed, it creates the token)
            [AllowAnonymous]
            [HttpPost("login")]
            public IActionResult Login(UserLoginDto dto)
            {
                try
                {
                    var user = dbcontext.Users.FirstOrDefault(x => x.Name == dto.Name);

                    if (user == null)
                    {
                        return Unauthorized("Invalid name or password");
                    }

                    var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);

                    if (result == PasswordVerificationResult.Failed)
                    {
                        return Unauthorized("Invalid name or password");
                    }

                    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
                    var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                    var claims = new[]
                    {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Name)
                };

                    var token = new JwtSecurityToken(
                        issuer: config["Jwt:Issuer"],
                        audience: config["Jwt:Audience"],
                        claims: claims,
                        expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(config["Jwt:DurationInMinutes"])),
                        signingCredentials: credentials);

                    return Ok(new
                    {
                        token = new JwtSecurityTokenHandler().WriteToken(token),
                        userId = user.Id,
                        name = user.Name
                    });
                }
                catch (Exception ex)
                {
                    return StatusCode(500, ex.Message);
                }
            }

            // GET api/user/5   (needs token)
            [HttpGet("{id}")]
            public IActionResult GetUserById(int id)
            {
                try
                {
                    var user = dbcontext.Users.Find(id);

                    if (user == null)
                    {
                        return NotFound();
                    }

                    return Ok(mapper.Map<UserDto>(user));
                }
                catch (Exception ex)
                {
                    return StatusCode(500, ex.Message);
                }
            }
        }
    }
