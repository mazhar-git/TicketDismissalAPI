using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TicketDismissalAPI.Data;
using TicketDismissalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace TicketDismissalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "Admin")]
    public class StateController : ControllerBase
    {
        private readonly AppDbContext _context;
        public StateController(AppDbContext context)
        {
            _context = context;
        }
        // GET: api/state
        [HttpGet]
        public async Task<ActionResult<IEnumerable<State>>> GetStates()
        {
            return await _context.States.ToListAsync();
        }

        // GET: api/state/5
        [HttpGet("{id}")]
        public async Task<ActionResult<State>> GetState(int id)
        {
            var state = await _context.States.FindAsync(id);
            if (state == null) return NotFound();
            return state;
        }
    }
}
