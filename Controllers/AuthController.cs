using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TicketDismissalAPI.Data;
using TicketDismissalAPI.DTO.User;
using TicketDismissalAPI.Interfaces;
using TicketDismissalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace TicketDismissalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IJwtService _jwtService;
        private readonly PasswordHasher<User> _passwordHasher;

        public AuthController(AppDbContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
            _passwordHasher = new PasswordHasher<User>();
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginDto request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.vUserName == request.vUserName);

            if (user == null)
                return Unauthorized("Invalid username or password");

            var result = _passwordHasher.VerifyHashedPassword(user, user.nPassword, request.nPassword);

            if (result == PasswordVerificationResult.Failed)
                return Unauthorized("Invalid username or password");

            if (!user.bIsActive)
                return Unauthorized("Invalid username or password");

            var token = _jwtService.GenerateToken(user);

            var response = new LoginResponseDto
            {
                Token = token,
                UserId = user.UserId,
                vName = user.vName,
                vRoleID = user.vRoleID,
                vUserName = user.vUserName,
                nPhoneNo = user.nPhoneNo,
                bIsActive = user.bIsActive
            };

            return Ok(response);
        }
    }
}
