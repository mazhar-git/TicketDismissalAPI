using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TicketDismissalAPI.Data;
using TicketDismissalAPI.DTO.Student;
using TicketDismissalAPI.Models;

namespace TicketDismissalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<Student> _passwordHasher;

        public StudentController(AppDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<Student>();
        }

        // GET: api/student?search=john&active=true
        [Authorize(Policy = "Admin")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudents(
            [FromQuery] string? search,
            [FromQuery] bool? active)
        {
            var q = _context.Students.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                q = q.Where(s =>
                    s.nEmail.Contains(search) ||
                    s.vFirstName.Contains(search) ||
                    s.vLastName.Contains(search));
            }
            if (active.HasValue)
                q = q.Where(s => s.bIsActive == active.Value);

            var list = await q
                .OrderByDescending(s => s.dtRegistration)
                .Select(s => new StudentDto
                {
                    StudentId = s.StudentId,
                    nEmail = s.nEmail,
                    vFirstName = s.vFirstName,
                    vMiddleInitial = s.vMiddleInitial,
                    vLastName = s.vLastName,
                    vSuffix = s.vSuffix,
                    dtRegistration = s.dtRegistration,
                    bIsActive = s.bIsActive,
                    bIsLocked = s.bIsLocked,
                    vLockDesc = s.vLockDesc,
                    iLockFix = s.iLockFix,
                    bPassChanged = s.bPassChanged ?? false,
                    bEmailVerified = s.bEmailVerified,
                    iStudentTheme = s.iStudentTheme,
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET: api/student/5
        [Authorize]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<StudentDto>> GetStudent(int id)
        {
            var studentIdClaim = User.FindFirst("studentId")?.Value;
            if (studentIdClaim != null)
            {
                if (!int.TryParse(studentIdClaim, out var currentStudentId))
                    return Unauthorized();
                if (id != currentStudentId)
                    return Forbid();
            }
            else if (!User.IsInRole("Admin"))
            {
                return Forbid();
            }

            var s = await _context.Students.FindAsync(id);
            if (s == null) return NotFound();

            return Ok(new StudentDto
            {
                StudentId = s.StudentId,
                nEmail = s.nEmail,
                vFirstName = s.vFirstName,
                vMiddleInitial = s.vMiddleInitial,
                vLastName = s.vLastName,
                vSuffix = s.vSuffix,
                dtRegistration = s.dtRegistration,
                bIsActive = s.bIsActive,
                bIsLocked = s.bIsLocked,
                vLockDesc = s.vLockDesc,
                iLockFix = s.iLockFix,
                bPassChanged = s.bPassChanged ?? false,
                bEmailVerified = s.bEmailVerified,
                iStudentTheme = s.iStudentTheme,
            });
        }

        // POST: api/student (admin creates manually — no password set)
        [Authorize(Policy = "Admin")]
        [HttpPost]
        public async Task<ActionResult<StudentDto>> CreateStudent(StudentUpdateDto dto)
        {
            if (await _context.Students.AnyAsync(s => s.nEmail == dto.nEmail))
                return Conflict(new { message = "Email already exists" });

            var student = new Student
            {
                nEmail = dto.nEmail,
                nPassword = "",                     // empty — user sets via reset flow
                vFirstName = dto.vFirstName,
                vMiddleInitial = dto.vMiddleInitial,
                vLastName = dto.vLastName,
                vSuffix = dto.vSuffix,
                dtRegistration = DateTime.Now,
                bIsActive = dto.bIsActive,
                bIsLocked = dto.bIsLocked,
                vLockDesc = dto.vLockDesc,
                iLockFix = dto.iLockFix,
                bEmailVerified = false,
                bPassChanged = false,
                iStudentTheme = dto.iStudentTheme,
                vMachineID = "",
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStudent), new { id = student.StudentId },
                new StudentDto { StudentId = student.StudentId, nEmail = student.nEmail });
        }

        // PUT: api/student/5
        [Authorize(Policy = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateStudent(int id, StudentUpdateDto dto)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            // email must be unique
            if (student.nEmail != dto.nEmail &&
                await _context.Students.AnyAsync(s => s.nEmail == dto.nEmail))
                return Conflict(new { message = "Email already exists" });

            student.nEmail = dto.nEmail;
            student.vFirstName = dto.vFirstName;
            student.vMiddleInitial = dto.vMiddleInitial;
            student.vLastName = dto.vLastName;
            student.vSuffix = dto.vSuffix;
            student.bIsActive = dto.bIsActive;
            student.bIsLocked = dto.bIsLocked;
            student.vLockDesc = dto.vLockDesc;
            student.iLockFix = dto.iLockFix;
            student.iStudentTheme = dto.iStudentTheme;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/student/5
        [Authorize(Policy = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
