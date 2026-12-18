using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketDismissalAPI.Data;
using TicketDismissalAPI.DTO.StudentPayment;
using TicketDismissalAPI.Models;

namespace TicketDismissalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "Admin")]
    public class StudentPaymentController : ControllerBase
    {
        private readonly AppDbContext _context;
        public StudentPaymentController(AppDbContext context) => _context = context;

        // GET: api/studentpayment/byStudentCourse/5
        [HttpGet("byStudentCourse/{studentCourseId:int}")]
        public async Task<ActionResult<IEnumerable<StudentPaymentDto>>> ByStudentCourse(int studentCourseId)
        {
            var list = await _context.StudentPayments
                .Where(p => p.StudentCourseId == studentCourseId)
                .OrderByDescending(p => p.dtPmntDate)
                .Select(p => new StudentPaymentDto
                {
                    PaymentId = p.PaymentId,
                    StudentCourseId = p.StudentCourseId,
                    OrderId = p.OrderId,
                    vMaker = p.vMaker,
                    mAmount = p.mAmount,
                    dtPmntDate = p.dtPmntDate,
                    vReceipt = p.vReceipt,
                    iPmntMethod = p.iPmntMethod,
                    vNameOnCard = p.vNameOnCard,
                    vCardName = p.vCardName,
                    vCardNum = p.vCardNum,
                    vTranID = p.vTranID,
                    vMoneyOrderNum = p.vMoneyOrderNum,
                    vDescription = p.vDescription,
                    vComPostedAt = p.vComPostedAt,
                    vIPAddr = p.vIPAddr,
                    iStatus = p.iStatus,
                    iBillState = p.iBillState,
                    vBillAddr = p.vBillAddr,
                    vBillAppSuit = p.vBillAppSuit,
                    vBillCity = p.vBillCity,
                    vBillZip = p.vBillZip,
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET: api/studentpayment/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<StudentPaymentDto>> Get(int id)
        {
            var p = await _context.StudentPayments.FindAsync(id);
            if (p == null) return NotFound();

            return Ok(new StudentPaymentDto
            {
                PaymentId = p.PaymentId,
                StudentCourseId = p.StudentCourseId,
                OrderId = p.OrderId,
                vMaker = p.vMaker,
                mAmount = p.mAmount,
                dtPmntDate = p.dtPmntDate,
                vReceipt = p.vReceipt,
                iPmntMethod = p.iPmntMethod,
                vNameOnCard = p.vNameOnCard,
                vCardName = p.vCardName,
                vCardNum = p.vCardNum,
                vTranID = p.vTranID,
                vMoneyOrderNum = p.vMoneyOrderNum,
                vDescription = p.vDescription,
                vComPostedAt = p.vComPostedAt,
                vIPAddr = p.vIPAddr,
                iStatus = p.iStatus,
                iBillState = p.iBillState,
                vBillAddr = p.vBillAddr,
                vBillAppSuit = p.vBillAppSuit,
                vBillCity = p.vBillCity,
                vBillZip = p.vBillZip,
            });
        }

        // POST: api/studentpayment
        [HttpPost]
        public async Task<ActionResult<StudentPaymentDto>> Create(StudentPaymentCreateDto dto)
        {
            var p = new StudentPayment
            {
                StudentCourseId = dto.StudentCourseId,
                OrderId = dto.OrderId,
                vMaker = dto.vMaker,
                mAmount = dto.mAmount,
                dtPmntDate = DateTime.Now,
                vReceipt = dto.vReceipt,
                iPmntMethod = dto.iPmntMethod,
                vNameOnCard = dto.vNameOnCard,
                vCardName = dto.vCardName,
                vCardNum = dto.vCardNum,
                vTranID = dto.vTranID,
                vWebPmnt = "",
                vMoneyOrderNum = dto.vMoneyOrderNum,
                vDescription = dto.vDescription,
                vComPostedAt = dto.vComPostedAt,
                vIPAddr = dto.vIPAddr,
                iStatus = dto.iStatus,
                iBillState = dto.iBillState,
                vBillAddr = dto.vBillAddr,
                vBillAppSuit = dto.vBillAppSuit,
                vBillCity = dto.vBillCity,
                vBillZip = dto.vBillZip,
            };
            _context.StudentPayments.Add(p);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = p.PaymentId },
                new StudentPaymentDto { PaymentId = p.PaymentId });
        }

        // PUT: api/studentpayment/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, StudentPaymentCreateDto dto)
        {
            var p = await _context.StudentPayments.FindAsync(id);
            if (p == null) return NotFound();

            p.StudentCourseId = dto.StudentCourseId;
            p.OrderId = dto.OrderId;
            p.vMaker = dto.vMaker;
            p.mAmount = dto.mAmount;
            p.vReceipt = dto.vReceipt;
            p.iPmntMethod = dto.iPmntMethod;
            p.vNameOnCard = dto.vNameOnCard;
            p.vCardName = dto.vCardName;
            p.vCardNum = dto.vCardNum;
            p.vTranID = dto.vTranID;
            p.vMoneyOrderNum = dto.vMoneyOrderNum;
            p.vDescription = dto.vDescription;
            p.vComPostedAt = dto.vComPostedAt;
            p.vIPAddr = dto.vIPAddr;
            p.iStatus = dto.iStatus;
            p.iBillState = dto.iBillState;
            p.vBillAddr = dto.vBillAddr;
            p.vBillAppSuit = dto.vBillAppSuit;
            p.vBillCity = dto.vBillCity;
            p.vBillZip = dto.vBillZip;
            // dtPmntDate never updated

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/studentpayment/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _context.StudentPayments.FindAsync(id);
            if (p == null) return NotFound();
            _context.StudentPayments.Remove(p);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
