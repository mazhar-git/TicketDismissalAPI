using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TicketDismissalAPI.Data;
using TicketDismissalAPI.DTO.Portal;
using TicketDismissalAPI.Interfaces;
using TicketDismissalAPI.Models;

namespace TicketDismissalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PortalController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IJwtService _jwtService;
        private readonly PasswordHasher<Student> _passwordHasher = new();
        public PortalController(AppDbContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        // GET: api/portal/states
        [AllowAnonymous]
        [HttpGet("states")]
        public async Task<ActionResult<IEnumerable<PortalStateDto>>> GetStates()
        {
            var list = await _context.States
                .Where(s => s.bIsActive)
                .OrderBy(s => s.vStateName)
                .Select(s => new PortalStateDto
                {
                    stateId = s.StateId,
                    vStateName = s.vStateName,
                    vCode = s.vCode,
                    bDRAvailable = s.bDRAvailable,
                    mDRPrice = s.mDRPrice,
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET: api/portal/courses/44
        [AllowAnonymous]
        [HttpGet("courses/{stateId:int}")]
        public async Task<ActionResult<IEnumerable<PortalCourseDto>>> GetCourses(int stateId)
        {
            var list = await _context.Courses
                .Where(c => c.iStateId == stateId && c.bIsActive)
                .Select(c => new PortalCourseDto
                {
                    courseId = c.CourseId,
                    vCourseName = c.vCourseName,
                    nDescription = c.nDescription,
                    mRetailFee = c.mRetailFee,
                    mDiscountFee = c.mDiscountFee,
                    bVideoCourse = c.bVideoCourse,
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET: api/portal/delivery/44
        [AllowAnonymous]
        [HttpGet("delivery/{stateId:int}")]
        public async Task<ActionResult<IEnumerable<PortalDeliveryDto>>> GetDelivery(int stateId)
        {
            var list = await _context.Database
                .SqlQueryRaw<PortalDeliveryDto>(
                    @"SELECT DeliveryId AS deliveryId,
                             vDelivery,
                             vDetail,
                             mPrice,
                             bRushProc,
                             bRushProcEdit,
                             bIsActive,
                             iSpeed,
                             bIsDefault,
                             vDelivery2
                      FROM dbo.fn_MastDelivery({0})
                      WHERE bIsActive = 1
                      ORDER BY iSpeed",
                    stateId)
                .ToListAsync();

            return Ok(list);
        }
        // GET: api/portal/options
        [AllowAnonymous]
        [HttpGet("options")]
        public async Task<ActionResult<IEnumerable<PortalOptionDto>>> GetOptions()
        {
            var list = await _context.MastOptions
                .Where(o => o.bIsActive)
                .OrderBy(o => o.ID)
                .Select(o => new PortalOptionDto
                {
                    optionId = o.ID,
                    vOption = o.vOption,
                    vDetail = o.vDetail,
                    mPrice = o.mPrice,
                    iBillItem = o.iBillItem,
                })
                .ToListAsync();

            return Ok(list);
        }

        // add this action:
        [AllowAnonymous]
        [HttpPost("order")]
        public async Task<ActionResult<PortalOrderResponseDto>> PlaceOrder(PortalOrderDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.nEmail))
                return BadRequest(new { message = "Email is required." });

            // 1. Find or create Student
            var email = dto.nEmail.Trim();
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.nEmail == email);

            // Anonymous callers must never receive a setup token for a student record that
            // already exists: that would let anyone who knows an email take over the account.
            if (student != null)
                return Conflict(new { message = "An account already exists for this email. Please log in, or contact support to finish setting it up." });

            if (student == null)
            {
                student = new Student
                {
                    nEmail = email,
                    nPassword = "",              // set in setup wizard
                    vFirstName = "",
                    vLastName = "",
                    dtRegistration = DateTime.Now,
                    bIsActive = true,
                    bIsLocked = false,
                    bPassChanged = false,
                    bEmailVerified = false,
                    iStudentTheme = 0,
                    vMachineID = "",
                };
                _context.Students.Add(student);
                await _context.SaveChangesAsync();
            }

            // 2. Create StudentCourse
            var enrollment = new StudentCourse
            {
                StudentId = student.StudentId,
                CourseId = dto.courseId,
                iStatus = 0,
                bIsPaid = dto.iPmntMethod == 1,
                iShipState = dto.stateId,
                vPhoneNum1 = dto.vPhoneNum1,
                iDrivingRec = dto.iDrivingRecord,
                bRushProcessing = dto.bRushProcessing,
                bEmailConfirm = dto.bEmailConfirmation,
                bAudioRead = dto.bAudioRead,
                bVideoCourse = dto.bVideoCourse,
                bVideoCourseTry = false,
                bCertificateOnHold = false,
                dtRegistered = DateTime.Now,
                iEditCount = 0,
                iPaymentOption = dto.iPmntMethod,
                iVerifType = 1,
                iTryCount = 1,
                iDelivery = dto.iDelivery,
                bIsUpgraded = false,
                bSmsSubscribe = false,
            };
            _context.StudentCourses.Add(enrollment);
            await _context.SaveChangesAsync();

            // 3. Call stored procedure to build the order
            await _context.Database.ExecuteSqlRawAsync(
                @"EXEC dbo.StudentOrderAddFirst
            @iStudentCourse = {0},
            @iDelivery = {1},
            @iDrivingRecord = {2},
            @bRushProcessing = {3},
            @bEmailConfirmation = {4},
            @bAudioRead = {5},
            @bVideoCourse = {6}",
                enrollment.StudentCourseId,
                dto.iDelivery,
                dto.iDrivingRecord,
                dto.bRushProcessing,
                dto.bEmailConfirmation,
                dto.bAudioRead,
                dto.bVideoCourse);

            // 4. Get the created order + total
            var order = await _context.StudentOrders
                .Where(o => o.StudentCourseId == enrollment.StudentCourseId)
                .OrderByDescending(o => o.dtDate)
                .FirstOrDefaultAsync();

            if (order == null)
                return StatusCode(500, new { message = "Order creation failed." });

            var orderTotal = await _context.StudentOrderItems
                .Where(it => it.OrderId == order.OrderId)
                .SumAsync(it => (decimal?)it.mAmount) ?? 0;

            // 5. Create payment row
            var payment = new StudentPayment
            {
                StudentCourseId = enrollment.StudentCourseId,
                OrderId = order.OrderId,
                vMaker = "Student",
                mAmount = orderTotal,
                dtPmntDate = DateTime.Now,
                vReceipt = "",
                iPmntMethod = dto.iPmntMethod,
                vNameOnCard = dto.vNameOnCard,
                vCardName = dto.vCardName,
                vCardNum = dto.vCardNum,
                vTranID = "",
                vWebPmnt = "",
                vMoneyOrderNum = null,
                vDescription = dto.iPmntMethod == 1 ? "Card payment" : "Mail-in pending",
                vComPostedAt = null,
                vIPAddr = HttpContext.Connection.RemoteIpAddress?.ToString(),
                iStatus = dto.iPmntMethod == 1 ? 1 : 0,
                iBillState = dto.stateId,
            };
            _context.StudentPayments.Add(payment);
            await _context.SaveChangesAsync();

            // 6. Issue setup token
            var setupToken = _jwtService.GenerateStudentSetupToken(
                student,
                enrollment.StudentCourseId);

            return Ok(new PortalOrderResponseDto
            {
                studentId = student.StudentId,
                studentCourseId = enrollment.StudentCourseId,
                setupToken = setupToken,
                orderTotal = orderTotal,
            });
        }

        [Authorize(Roles = "StudentSetup")]
        [HttpGet("setup")]
        public async Task<ActionResult<PortalSetupProfileDto>> GetSetupProfile()
        {
            if (!TryGetSetupClaims(out var studentId, out var studentCourseId))
                return Unauthorized();

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == studentId);
            var enrollment = await _context.StudentCourses
                .FirstOrDefaultAsync(sc =>
                    sc.StudentCourseId == studentCourseId &&
                    sc.StudentId == studentId);

            if (student == null || enrollment == null)
                return NotFound();

            return Ok(new PortalSetupProfileDto
            {
                nEmail = student.nEmail,
                vFirstName = student.vFirstName,
                vMiddleInitial = student.vMiddleInitial,
                vLastName = student.vLastName,
                vSuffix = student.vSuffix,
                dtDOB = enrollment.dtDOB,
                vEyeColour = enrollment.vEyeColour,
                cGender = enrollment.cGender,
                vDrivingLicNum = enrollment.vDrivingLicNum,
                iDrivingLicState = enrollment.iDrivingLicState,
                vPhoneNum1 = enrollment.vPhoneNum1,
                vPhoneNum2 = enrollment.vPhoneNum2,
                vShipAddr = enrollment.vShipAddr,
                vShipAppSuit = enrollment.vShipAppSuit,
                vShipCity = enrollment.vShipCity,
                iShipState = enrollment.iShipState,
                vShipZip = enrollment.vShipZip,
            });
        }

        [Authorize(Roles = "StudentSetup")]
        [HttpPost("setup/complete")]
        public async Task<IActionResult> CompleteSetup(PortalSetupCompleteDto dto)
        {
            if (!TryGetSetupClaims(out var studentId, out var studentCourseId))
                return Unauthorized();

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == studentId);
            var enrollment = await _context.StudentCourses
                .FirstOrDefaultAsync(sc =>
                    sc.StudentCourseId == studentCourseId &&
                    sc.StudentId == studentId);

            if (student == null || enrollment == null)
                return NotFound();

            if (!string.IsNullOrWhiteSpace(student.nPassword) ||
                student.bPassChanged == true)
            {
                return Conflict(new { message = "Student setup has already been completed." });
            }

            if (dto.dtDOB!.Value.Date >= DateTime.Today)
                return BadRequest(new { message = "Date of birth must be in the past." });

            if (!await _context.States.AnyAsync(s =>
                    s.StateId == dto.iShipState!.Value && s.bIsActive))
            {
                return BadRequest(new { message = "Select a valid shipping state." });
            }

            if (dto.iDrivingLicState.HasValue &&
                !await _context.States.AnyAsync(s =>
                    s.StateId == dto.iDrivingLicState.Value && s.bIsActive))
            {
                return BadRequest(new { message = "Select a valid driver's license state." });
            }

            if (string.IsNullOrWhiteSpace(dto.vDrivingLicNum) !=
                !dto.iDrivingLicState.HasValue)
            {
                return BadRequest(new
                {
                    message = "Provide both the driver's license number and state, or leave both blank."
                });
            }

            student.nPassword = _passwordHasher.HashPassword(student, dto.nPassword);
            student.vFirstName = dto.vFirstName.Trim();
            student.vMiddleInitial = NormalizeOptional(dto.vMiddleInitial);
            student.vLastName = dto.vLastName.Trim();
            student.vSuffix = NormalizeOptional(dto.vSuffix);
            student.bPassChanged = true;

            enrollment.dtDOB = dto.dtDOB.Value.Date;
            enrollment.vEyeColour = NormalizeOptional(dto.vEyeColour);
            enrollment.cGender = dto.cGender;
            enrollment.vDrivingLicNum = NormalizeOptional(dto.vDrivingLicNum);
            enrollment.iDrivingLicState = dto.iDrivingLicState;
            enrollment.vPhoneNum1 = dto.vPhoneNum1.Trim();
            enrollment.vPhoneNum2 = NormalizeOptional(dto.vPhoneNum2);
            enrollment.vShipAddr = dto.vShipAddr.Trim();
            enrollment.vShipAppSuit = NormalizeOptional(dto.vShipAppSuit);
            enrollment.vShipCity = dto.vShipCity.Trim();
            enrollment.iShipState = dto.iShipState;
            enrollment.vShipZip = dto.vShipZip.Trim();

            await using var transaction = await _context.Database.BeginTransactionAsync();
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new
            {
                token = _jwtService.GenerateStudentToken(student),
                studentId = student.StudentId,
                nEmail = student.nEmail,
                vFirstName = student.vFirstName,
                vMiddleInitial = student.vMiddleInitial,
                vLastName = student.vLastName,
                vSuffix = student.vSuffix,
                bEmailVerified = student.bEmailVerified,
            });
        }

        private bool TryGetSetupClaims(out int studentId, out int studentCourseId)
        {
            studentId = 0;
            studentCourseId = 0;

            return int.TryParse(User.FindFirst("studentId")?.Value, out studentId) &&
                   int.TryParse(User.FindFirst("studentCourseId")?.Value, out studentCourseId);
        }

        private static string? NormalizeOptional(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    }
    }
