using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TicketDismissalAPI.Data;
using TicketDismissalAPI.DTO.Student;
using TicketDismissalAPI.Interfaces;
using TicketDismissalAPI.Models;
using TicketDismissalAPI.Services;      

namespace TicketDismissalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentAuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<Student> _passwordHasher;
        private readonly IJwtService _jwtService;

        public StudentAuthController(AppDbContext context, IJwtService jwtService)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<Student>();
            _jwtService = jwtService;
        }

        // POST: api/studentauth/register
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(StudentRegisterDto dto)
        {
            if (await _context.Students.AnyAsync(s => s.nEmail == dto.nEmail))
                return Conflict(new { message = "Email already registered" });

            var s = new Student
            {
                nEmail = dto.nEmail,
                nPassword = _passwordHasher.HashPassword(null!, dto.nPassword),
                vFirstName = dto.vFirstName,
                vMiddleInitial = dto.vMiddleInitial,
                vLastName = dto.vLastName,
                vSuffix = dto.vSuffix,
                dtRegistration = DateTime.Now,
                bIsActive = true,
                bIsLocked = false,
                bPassChanged = true,
                bEmailVerified = false,
                iStudentTheme = 0,
                vMachineID = "",
            };

            _context.Students.Add(s);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Registration successful", studentId = s.StudentId });
        }

        // POST: api/studentauth/login
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(StudentLoginDto request)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.nEmail == request.nEmail);

            if (student == null)
                return Unauthorized(new { message = "Invalid email or password" });

            if (student.bIsLocked)
                return Unauthorized(new { message = "Account is locked. Contact support." });

            if (!student.bIsActive)
                return Unauthorized(new { message = "Account is inactive." });

            if (string.IsNullOrEmpty(student.nPassword))
                return Unauthorized(new { message = "Password not set. Please reset your password." });

            var result = _passwordHasher.VerifyHashedPassword(student, student.nPassword, request.nPassword);
            if (result == PasswordVerificationResult.Failed)
                return Unauthorized(new { message = "Invalid email or password" });

            // transparent rehash if algorithm upgraded
            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                student.nPassword = _passwordHasher.HashPassword(student, request.nPassword);
                await _context.SaveChangesAsync();
            }

            var token = _jwtService.GenerateStudentToken(student);

            return Ok(new
            {
                token = token,
                studentId = student.StudentId,
                nEmail = student.nEmail,
                vFirstName = student.vFirstName,
                vMiddleInitial = student.vMiddleInitial,
                vLastName = student.vLastName,
                vSuffix = student.vSuffix,
                bPassChanged = student.bPassChanged ?? false,
                bEmailVerified = student.bEmailVerified,
                role = "Student",
            });
        }

        // POST: api/studentauth/change-password
        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(StudentChangePasswordDto dto)
        {
            // 1. Identify the student from the JWT
            var idClaim = User.FindFirst("studentId")?.Value
                       ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(idClaim, out var studentId))
                return Unauthorized();

            // 2. Load the student
            var student = await _context.Students.FindAsync(studentId);
            if (student == null) return NotFound();

            // 3. Verify current password
            var verify = _passwordHasher.VerifyHashedPassword(student, student.nPassword, dto.CurrentPassword);
            if (verify == PasswordVerificationResult.Failed)
                return BadRequest(new { message = "Current password is incorrect" });

            // 4. Hash and store the new one
            student.nPassword = _passwordHasher.HashPassword(student, dto.NewPassword);
            student.bPassChanged = true;
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
