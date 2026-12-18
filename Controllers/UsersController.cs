using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TicketDismissalAPI.Data;
using TicketDismissalAPI.Models;
using Microsoft.EntityFrameworkCore;
using TicketDismissalAPI.DTO.User;

namespace TicketDismissalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher;
        
        public UsersController(AppDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
        }

        // GET: api/users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
        {
            return await _context.Users.Select(user => new UserDto
            {
                UserId = user.UserId,
                vName = user.vName,
                vRoleID = user.vRoleID,
                vUserName = user.vUserName,
                nPhoneNo = user.nPhoneNo,
                vEmail = user.vEmail, 
                bIsActive = user.bIsActive
            }).ToListAsync();
        }

        // GET: api/users/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            return new UserDto
            {
                UserId = user.UserId,
                vName = user.vName,
                vRoleID = user.vRoleID,
                vUserName = user.vUserName,
                nPhoneNo = user.nPhoneNo,
                vEmail = user.vEmail,
                bIsActive = user.bIsActive
            };
        }

        // POST: api/users
        [HttpPost]
        public async Task<ActionResult<UserDto>> PostUser(UserCreateDto dto)
        {
            var user = new User
            {
                vName = dto.vName,
                vRoleID = dto.vRoleID,
                vUserName = dto.vUserName,
                nPassword = _passwordHasher.HashPassword(null!, dto.nPassword),
                nPhoneNo = dto.nPhoneNo,
                vEmail = dto.vEmail,
                bIsSuperAdmin = dto.bIsSuperAdmin,
                nCode = dto.nCode,
                bIsActive = dto.bIsActive
               
                
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.UserId }, new UserDto
            {
                UserId = user.UserId,
                vName = user.vName,
                vRoleID = user.vRoleID,
                vUserName = user.vUserName,
                nPhoneNo = user.nPhoneNo,
                vEmail = user.vEmail,
                bIsSuperAdmin = user.bIsSuperAdmin,
                nCode = user.nCode,
                bIsActive = user.bIsActive
            });
        }

        // PUT: api/users/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUser(int id, UserUpdateDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.vName = dto.vName;
            user.vRoleID = dto.vRoleID;
            user.vUserName = dto.vUserName;
            user.nPhoneNo = dto.nPhoneNo;
            user.vEmail = dto.vEmail;
            user.bIsActive = dto.bIsActive;

            if (!string.IsNullOrEmpty(dto.nPassword))
            {
                user.nPassword = _passwordHasher.HashPassword(user, dto.nPassword);
            }

            _context.Entry(user).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/users/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
