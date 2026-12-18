using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TicketDismissalAPI.Data;
using TicketDismissalAPI.DTO.StudentOrder;
using Microsoft.EntityFrameworkCore;

namespace TicketDismissalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "Admin")]
    public class StudentOrderController : ControllerBase
    {
        private readonly AppDbContext _context;
        public StudentOrderController(AppDbContext context) => _context = context;

        // GET: api/studentorder/byStudentCourse/5
        [HttpGet("byStudentCourse/{studentCourseId:int}")]
        public async Task<ActionResult<IEnumerable<StudentOrderDto>>> ByStudentCourse(int studentCourseId)
        {
            var orders = await _context.StudentOrders
                .Where(o => o.StudentCourseId == studentCourseId)
                .OrderByDescending(o => o.dtDate)
                .Select(o => new StudentOrderDto
                {
                    OrderId = o.OrderId,
                    StudentCourseId = o.StudentCourseId,
                    dtDate = o.dtDate,
                    items = _context.StudentOrderItems
                        .Where(it => it.OrderId == o.OrderId)
                        .OrderBy(it => it.OrderItemId)
                        .Select(it => new StudentOrderItemDto
                        {
                            OrderItemId = it.OrderItemId,
                            OrderId = it.OrderId,
                            iItemType = it.iItemType,
                            itemTypeText = _context.MastBillItems
                                .Where(b => b.MastBillItemId == it.iItemType)
                                .Select(b => b.vText)
                                .FirstOrDefault(),
                            iItemID = it.iItemID,
                            vItemText = it.vItemText,
                            mAmount = it.mAmount,
                        })
                        .ToList(),
                    total = _context.StudentOrderItems
                        .Where(it => it.OrderId == o.OrderId)
                        .Sum(it => (decimal?)it.mAmount) ?? 0,
                })
                .ToListAsync();

            return Ok(orders);
        }
    }
}
