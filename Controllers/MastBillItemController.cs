using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TicketDismissalAPI.Data;
using TicketDismissalAPI.DTO.MastBillItem;
using Microsoft.EntityFrameworkCore;

namespace TicketDismissalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "Admin")]
    public class MastBillItemController : ControllerBase
    {
        private readonly AppDbContext _context;
        public MastBillItemController(AppDbContext context) => _context = context;

        // GET: api/mastbillitem
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MastBillItemDto>>> GetAll()
        {
            var list = await _context.MastBillItems
                .OrderBy(x => x.MastBillItemId)
                .Select(x => new MastBillItemDto
                {
                    MastBillItemId = x.MastBillItemId,
                    vText = x.vText,
                })
                .ToListAsync();

            return Ok(list);
        }
    }
}
