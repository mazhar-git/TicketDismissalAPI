using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TicketDismissalAPI.Data;
using TicketDismissalAPI.DTO.Course;
using TicketDismissalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace TicketDismissalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "Admin")]
    public class CourseController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CourseController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/course
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CourseDto>>> GetCourses()
        {
            var courses = await _context.Courses
                .Select(c => new CourseDto
                {
                    CourseId = c.CourseId,
                    iStateId = c.iStateId,
                    vCourseName = c.vCourseName,
                    nDescription = c.nDescription,
                    mRetailFee = c.mRetailFee,
                    mDiscountFee = c.mDiscountFee,
                    bIsActive = c.bIsActive
                }).ToListAsync();

            return Ok(courses);
        }

        // GET: api/course/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Course>> GetCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
                return NotFound();

            return course;
        }

        // POST: api/course
        [HttpPost]
        public async Task<ActionResult<CourseDto>> CreateCourse(CourseCreateDto dto)
        {
            var course = new Course
            {
                iStateId = dto.iStateId,
                vCourseName = dto.vCourseName,
                nDescription = dto.nDescription,
                nDescription2 = dto.nDescription2,
                mRetailFee = dto.mRetailFee,
                mDiscountFee = dto.mDiscountFee,
                mDuplicatePrice = dto.mDuplicateFee,
                iPaymentOption = dto.iPaymentOption,
                iCertAcct = dto.iCertAcct,
                vCourseProvider = dto.vCourseProvider,
                vSchoolClass = dto.vSchoolClass,
                vInstructor = dto.vInstructor,
                vReason = dto.vReason,
                bOnReview = dto.bOnReview,
                dtCreatedOn = DateTime.Now,
                dtLastUpdate = DateTime.Now,
                bIsActive = dto.bIsActive,
                bShowInMap = dto.bShowInMap,
                iChatbot = dto.iChatbot,
                bVideoCourse = dto.bVideoCourse,
                vIntroVideo = dto.vIntroVideo,
                vFinishVideo = dto.vFinishVideo
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCourse), new { id = course.CourseId }, new CourseDto
            {
                CourseId = course.CourseId,
                vCourseName = course.vCourseName,
                nDescription = course.nDescription,
                mRetailFee = course.mRetailFee,
                mDiscountFee = course.mDiscountFee,
                bIsActive = course.bIsActive
            });
        }

        // PUT: api/course/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCourse(int id, CourseUpdateDto dto)
        {
            if (id != dto.CourseId)
                return BadRequest("Course ID mismatch.");

            var course = await _context.Courses.FindAsync(id);
            if (course == null)
                return NotFound();

            course.vCourseName = dto.vCourseName;
            course.nDescription = dto.nDescription;
            course.nDescription2 = dto.nDescription2;
            course.mRetailFee = dto.mRetailFee;
            course.mDiscountFee = dto.mDiscountFee;
            course.mDuplicatePrice = dto.mDuplicateFee;
            course.iPaymentOption = dto.iPaymentOption;
            course.vCourseProvider = dto.vCourseProvider;
            course.vSchoolClass = dto.vSchoolClass;
            course.vInstructor = dto.vInstructor;
            course.vReason = dto.vReason;
            course.bOnReview = dto.bOnReview;
            course.bIsActive = dto.bIsActive;
            course.bShowInMap = dto.bShowInMap;
            course.iChatbot = dto.iChatbot;
            course.bVideoCourse = dto.bVideoCourse;
            course.vIntroVideo = dto.vIntroVideo;
            course.vFinishVideo = dto.vFinishVideo;
            course.dtLastUpdate = DateTime.Now;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/course/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
                return NotFound();

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
