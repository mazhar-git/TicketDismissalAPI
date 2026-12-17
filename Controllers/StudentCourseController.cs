using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TicketDismissalAPI.Data;
using TicketDismissalAPI.DTO.StudentCourse;
using TicketDismissalAPI.Models;

namespace TicketDismissalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentCourseController : ControllerBase
    {
        private readonly AppDbContext _context;
        public StudentCourseController(AppDbContext context) => _context = context;

        // GET: api/studentcourse/byStudent/5
        [Authorize]
        [HttpGet("byStudent/{studentId:int}")]
        public async Task<ActionResult<IEnumerable<StudentCourseDto>>> ByStudent(int studentId)
        {
            var studentIdClaim = User.FindFirst("studentId")?.Value;
            if (studentIdClaim != null)
            {
                if (!int.TryParse(studentIdClaim, out var currentStudentId))
                    return Unauthorized();
                if (studentId != currentStudentId)
                    return Forbid();
            }
            else if (!int.TryParse(
                         User.FindFirst(ClaimTypes.Role)?.Value,
                         out var adminRoleId) ||
                     adminRoleId <= 0)
            {
                return Forbid();
            }

            var list = await _context.StudentCourses
                .Where(sc => sc.StudentId == studentId)
                .OrderByDescending(sc => sc.dtRegistered)
                .Select(sc => new StudentCourseDto
                {
                    StudentCourseId = sc.StudentCourseId,
                    StudentId = sc.StudentId,
                    CourseId = sc.CourseId,
                    CourseName = _context.Courses
                                        .Where(c => c.CourseId == sc.CourseId)
                                        .Select(c => c.vCourseName)
                                        .FirstOrDefault(),
                    iStatus = sc.iStatus,
                    bIsPaid = sc.bIsPaid,
                    vShipAddr = sc.vShipAddr,
                    vShipAppSuit = sc.vShipAppSuit,
                    vShipCity = sc.vShipCity,
                    iShipState = sc.iShipState,
                    vShipZip = sc.vShipZip,
                    vBillAddr = sc.vBillAddr,
                    vBillAppSuit = sc.vBillAppSuit,
                    vBillCity = sc.vBillCity,
                    iBillState = sc.iBillState,
                    vBillZip = sc.vBillZip,
                    vPhoneNum1 = sc.vPhoneNum1,
                    vPhoneNum2 = sc.vPhoneNum2,
                    vDrivingLicNum = sc.vDrivingLicNum,
                    iDrivingLicState = sc.iDrivingLicState,
                    vLicensePlate = sc.vLicensePlate,
                    dtDOB = sc.dtDOB,
                    cGender = sc.cGender,
                    vEyeColour = sc.vEyeColour,
                    vSSN = sc.vSSN,
                    vAuditNum = sc.vAuditNum,
                    vTicketNum = sc.vTicketNum,
                    iCounty = sc.iCounty,
                    iCourt = sc.iCourt,
                    iDelivery = sc.iDelivery,
                    iDrivingRec = sc.iDrivingRec,
                    bRushProcessing = sc.bRushProcessing,
                    bEmailConfirm = sc.bEmailConfirm,
                    bAudioRead = sc.bAudioRead,
                    bIsUpgraded = sc.bIsUpgraded,
                    dtRegistered = sc.dtRegistered,
                    dtCompleted = sc.dtCompleted,
                    vAffiliateCode = sc.vAffiliateCode,
                    iTryCount = sc.iTryCount,
                    iEditCount = sc.iEditCount,
                    dtAppliedOn = sc.dtAppliedOn,
                    iRegType = sc.iRegType,
                    iPaymentOption = sc.iPaymentOption,
                    iProgress = sc.iProgress,
                    iReason = sc.iReason,
                    bSmsSubscribe = sc.bSmsSubscribe,
                    iVerifType = sc.iVerifType,
                    bVideoCourse = sc.bVideoCourse,
                    bVideoCourseTry = sc.bVideoCourseTry,
                    bCertificateOnHold = sc.bCertificateOnHold,
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET: api/studentcourse/5
        [Authorize(Roles = "Student")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<StudentCourseDto>> Get(int id)
        {
            var idClaim = User.FindFirst("studentId")?.Value
                       ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(idClaim, out var currentStudentId))
                return Unauthorized();

            var sc = await _context.StudentCourses
                .FirstOrDefaultAsync(course =>
                    course.StudentCourseId == id && course.StudentId == currentStudentId);
            if (sc == null) return NotFound();

            return Ok(new StudentCourseDto
            {
                StudentCourseId = sc.StudentCourseId,
                StudentId = sc.StudentId,
                CourseId = sc.CourseId,
                CourseName = await _context.Courses
                                        .Where(c => c.CourseId == sc.CourseId)
                                        .Select(c => c.vCourseName)
                                        .FirstOrDefaultAsync(),
                iStatus = sc.iStatus,
                bIsPaid = sc.bIsPaid,
                vShipAddr = sc.vShipAddr,
                vShipAppSuit = sc.vShipAppSuit,
                vShipCity = sc.vShipCity,
                iShipState = sc.iShipState,
                vShipZip = sc.vShipZip,
                vBillAddr = sc.vBillAddr,
                vBillAppSuit = sc.vBillAppSuit,
                vBillCity = sc.vBillCity,
                iBillState = sc.iBillState,
                vBillZip = sc.vBillZip,
                vPhoneNum1 = sc.vPhoneNum1,
                vPhoneNum2 = sc.vPhoneNum2,
                vDrivingLicNum = sc.vDrivingLicNum,
                iDrivingLicState = sc.iDrivingLicState,
                vLicensePlate = sc.vLicensePlate,
                dtDOB = sc.dtDOB,
                cGender = sc.cGender,
                vEyeColour = sc.vEyeColour,
                vSSN = sc.vSSN,
                vAuditNum = sc.vAuditNum,
                vTicketNum = sc.vTicketNum,
                iCounty = sc.iCounty,
                iCourt = sc.iCourt,
                iDelivery = sc.iDelivery,
                iDrivingRec = sc.iDrivingRec,
                bRushProcessing = sc.bRushProcessing,
                bEmailConfirm = sc.bEmailConfirm,
                bAudioRead = sc.bAudioRead,
                bIsUpgraded = sc.bIsUpgraded,
                dtRegistered = sc.dtRegistered,
                dtCompleted = sc.dtCompleted,
                vAffiliateCode = sc.vAffiliateCode,
                iTryCount = sc.iTryCount,
                iEditCount = sc.iEditCount,
                dtAppliedOn = sc.dtAppliedOn,
                iRegType = sc.iRegType,
                iPaymentOption = sc.iPaymentOption,
                iProgress = sc.iProgress,
                iReason = sc.iReason,
                bSmsSubscribe = sc.bSmsSubscribe,
                iVerifType = sc.iVerifType,
                bVideoCourse = sc.bVideoCourse,
                bVideoCourseTry = sc.bVideoCourseTry,
                bCertificateOnHold = sc.bCertificateOnHold,
            });
        }

        // GET: api/studentcourse/5/index
        [Authorize(Roles = "Student")]
        [HttpGet("{id:int}/index")]
        public async Task<ActionResult<StudentCourseIndexDto>> GetCourseIndex(int id)
        {
            var idClaim = User.FindFirst("studentId")?.Value
                       ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(idClaim, out var currentStudentId))
                return Unauthorized();

            var studentCourse = await _context.StudentCourses
                .AsNoTracking()
                .FirstOrDefaultAsync(sc =>
                    sc.StudentCourseId == id && sc.StudentId == currentStudentId);
            if (studentCourse == null) return NotFound();

            var course = await _context.Courses
                .AsNoTracking()
                .Where(c => c.CourseId == studentCourse.CourseId)
                .Select(c => new { c.CourseId, c.vCourseName, c.vIntroVideo })
                .FirstOrDefaultAsync();
            if (course == null) return NotFound();

            var chapters = await _context.Chapters
                .AsNoTracking()
                .Where(chapter => chapter.CourseId == course.CourseId)
                .OrderBy(chapter => chapter.iSerial)
                .Select(chapter => new
                {
                    chapter.ChapterId,
                    chapter.iSerial,
                    chapter.vChapterName,
                    chapter.bFinalChapter
                })
                .ToListAsync();

            var chapterIds = chapters.Select(chapter => chapter.ChapterId).ToList();
            var pages = await _context.Pages
                .AsNoTracking()
                .Where(page => chapterIds.Contains(page.ChapterId))
                .OrderBy(page => page.iOrder)
                .Select(page => new
                {
                    page.PageId,
                    page.ChapterId,
                    page.vPageTitle,
                    page.iOrder,
                    page.iMinute,
                    page.iSecond
                })
                .ToListAsync();

            var pagesByChapter = pages
                .GroupBy(page => page.ChapterId)
                .ToDictionary(group => group.Key, group => group.ToList());

            var result = new StudentCourseIndexDto
            {
                StudentCourseId = studentCourse.StudentCourseId,
                CourseId = course.CourseId,
                CourseName = course.vCourseName,
                IntroVideo = string.IsNullOrWhiteSpace(course.vIntroVideo)
                    ? null
                    : course.vIntroVideo,
                ProgressPercent = studentCourse.iProgress,
                Chapters = chapters.Select(chapter =>
                {
                    var chapterPages = pagesByChapter.TryGetValue(chapter.ChapterId, out var items)
                        ? items
                        : pages.Take(0).ToList();
                    var totalSeconds = chapterPages.Sum(page =>
                        Math.Max(0, page.iMinute) * 60 + Math.Max(0, page.iSecond));

                    return new ChapterIndexDto
                    {
                        ChapterId = chapter.ChapterId,
                        iSerial = chapter.iSerial,
                        ChapterName = chapter.vChapterName,
                        IsFinalChapter = chapter.bFinalChapter,
                        Duration = FormatDuration(totalSeconds),
                        Pages = chapterPages.Select(page =>
                        {
                            var pageSeconds = Math.Max(0, page.iSecond);
                            var pageMinutes = Math.Max(0, page.iMinute);

                            return new PageIndexDto
                            {
                                PageId = page.PageId,
                                Title = page.vPageTitle,
                                Order = page.iOrder,
                                DurationMinutes = pageMinutes,
                                DurationSeconds = pageSeconds,
                                Duration = FormatDuration(pageMinutes * 60 + pageSeconds)
                            };
                        }).ToList()
                    };
                }).ToList()
            };

            return Ok(result);
        }

        private static string FormatDuration(int totalSeconds) =>
            $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";

        // POST: api/studentcourse
        [HttpPost]
        public async Task<ActionResult<StudentCourseDto>> Create(StudentCourseCreateDto dto)
        {
            var sc = new StudentCourse
            {
                StudentId = dto.StudentId,
                CourseId = dto.CourseId,
                iStatus = dto.iStatus,
                bIsPaid = dto.bIsPaid,
                vShipAddr = dto.vShipAddr,
                vShipAppSuit = dto.vShipAppSuit,
                vShipCity = dto.vShipCity,
                iShipState = dto.iShipState,
                vShipZip = dto.vShipZip,
                vBillAddr = dto.vBillAddr,
                vBillAppSuit = dto.vBillAppSuit,
                vBillCity = dto.vBillCity,
                iBillState = dto.iBillState,
                vBillZip = dto.vBillZip,
                vPhoneNum1 = dto.vPhoneNum1,
                vPhoneNum2 = dto.vPhoneNum2,
                vDrivingLicNum = dto.vDrivingLicNum,
                iDrivingLicState = dto.iDrivingLicState,
                vLicensePlate = dto.vLicensePlate,
                dtDOB = dto.dtDOB,
                cGender = dto.cGender,
                vEyeColour = dto.vEyeColour,
                vSSN = dto.vSSN,
                vAuditNum = dto.vAuditNum,
                vTicketNum = dto.vTicketNum,
                iCounty = dto.iCounty,
                iCourt = dto.iCourt,
                iDelivery = dto.iDelivery,
                iDrivingRec = dto.iDrivingRec,
                bRushProcessing = dto.bRushProcessing,
                bEmailConfirm = dto.bEmailConfirm,
                bAudioRead = dto.bAudioRead,
                bIsUpgraded = dto.bIsUpgraded,
                dtRegistered = DateTime.Now,     // server-set
                dtCompleted = dto.dtCompleted,
                vAffiliateCode = dto.vAffiliateCode,
                iTryCount = dto.iTryCount,
                iEditCount = dto.iEditCount,
                dtAppliedOn = dto.dtAppliedOn,
                iRegType = dto.iRegType,
                iPaymentOption = dto.iPaymentOption,
                iProgress = dto.iProgress,
                iReason = dto.iReason,
                bSmsSubscribe = dto.bSmsSubscribe,
                iVerifType = dto.iVerifType,
                bVideoCourse = dto.bVideoCourse,
                bVideoCourseTry = dto.bVideoCourseTry,
                bCertificateOnHold = dto.bCertificateOnHold,
            };

            _context.StudentCourses.Add(sc);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = sc.StudentCourseId },
                new StudentCourseDto { StudentCourseId = sc.StudentCourseId });
        }

        // PUT: api/studentcourse/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, StudentCourseCreateDto dto)
        {
            var sc = await _context.StudentCourses.FindAsync(id);
            if (sc == null) return NotFound();

            sc.StudentId = dto.StudentId;
            sc.CourseId = dto.CourseId;
            sc.iStatus = dto.iStatus;
            sc.bIsPaid = dto.bIsPaid;
            sc.vShipAddr = dto.vShipAddr;
            sc.vShipAppSuit = dto.vShipAppSuit;
            sc.vShipCity = dto.vShipCity;
            sc.iShipState = dto.iShipState;
            sc.vShipZip = dto.vShipZip;
            sc.vBillAddr = dto.vBillAddr;
            sc.vBillAppSuit = dto.vBillAppSuit;
            sc.vBillCity = dto.vBillCity;
            sc.iBillState = dto.iBillState;
            sc.vBillZip = dto.vBillZip;
            sc.vPhoneNum1 = dto.vPhoneNum1;
            sc.vPhoneNum2 = dto.vPhoneNum2;
            sc.vDrivingLicNum = dto.vDrivingLicNum;
            sc.iDrivingLicState = dto.iDrivingLicState;
            sc.vLicensePlate = dto.vLicensePlate;
            sc.dtDOB = dto.dtDOB;
            sc.cGender = dto.cGender;
            sc.vEyeColour = dto.vEyeColour;
            sc.vSSN = dto.vSSN;
            sc.vAuditNum = dto.vAuditNum;
            sc.vTicketNum = dto.vTicketNum;
            sc.iCounty = dto.iCounty;
            sc.iCourt = dto.iCourt;
            sc.iDelivery = dto.iDelivery;
            sc.iDrivingRec = dto.iDrivingRec;
            sc.bRushProcessing = dto.bRushProcessing;
            sc.bEmailConfirm = dto.bEmailConfirm;
            sc.bAudioRead = dto.bAudioRead;
            sc.bIsUpgraded = dto.bIsUpgraded;
            sc.dtCompleted = dto.dtCompleted;
            sc.vAffiliateCode = dto.vAffiliateCode;
            sc.iTryCount = dto.iTryCount;
            sc.iEditCount = dto.iEditCount;
            sc.dtAppliedOn = dto.dtAppliedOn;
            sc.iRegType = dto.iRegType;
            sc.iPaymentOption = dto.iPaymentOption;
            sc.iProgress = dto.iProgress;
            sc.iReason = dto.iReason;
            sc.bSmsSubscribe = dto.bSmsSubscribe;
            sc.iVerifType = dto.iVerifType;
            sc.bVideoCourse = dto.bVideoCourse;
            sc.bVideoCourseTry = dto.bVideoCourseTry;
            sc.bCertificateOnHold = dto.bCertificateOnHold;
            // dtRegistered intentionally not updated

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/studentcourse/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var sc = await _context.StudentCourses.FindAsync(id);
            if (sc == null) return NotFound();
            _context.StudentCourses.Remove(sc);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
