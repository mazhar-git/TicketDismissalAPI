using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TicketDismissalAPI.Data;
using TicketDismissalAPI.DTO.Page;
using Microsoft.EntityFrameworkCore;
using TicketDismissalAPI.Models;

namespace TicketDismissalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "Admin")]
    public class PageController : ControllerBase
    {
        private readonly AppDbContext _context;
        public PageController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/page
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PageDto>>> GetPages()
        {
            var pages = await _context.Pages
                .OrderBy(p => p.ChapterId)
                .ThenBy(p => p.iOrder)
                .Select(p => new PageDto
                {
                    PageId = p.PageId,
                    ChapterId = p.ChapterId,
                    vPageTitle = p.vPageTitle,
                    iOrder = p.iOrder,
                    nContent = p.nContent,
                    viFrame = p.viFrame,
                    iSubType = p.iSubType,
                    iTemplate = p.iTemplate,
                    iFirstPage = p.iFirstPage,
                    iMinute = p.iMinute,
                    iSecond = p.iSecond,
                    dtCreatedOn = p.dtCreatedOn,
                    dtLastUpdate = p.dtLastUpdate,
                    iSignQuiz = p.iSignQuiz,
                    iChatbot = p.iChatbot,
                }).ToListAsync();

            return Ok(pages);
        }

        // GET: api/page/byChapter/5
        [HttpGet("byChapter/{chapterId:int}")]
        public async Task<ActionResult<IEnumerable<PageDto>>> GetPagesByChapter(int chapterId)
        {
            var pages = await _context.Pages
                .Where(p => p.ChapterId == chapterId)
                .OrderBy(p => p.iOrder)
                .Select(p => new PageDto
                {
                    PageId = p.PageId,
                    ChapterId = p.ChapterId,
                    vPageTitle = p.vPageTitle,
                    iOrder = p.iOrder,
                    nContent = p.nContent,
                    viFrame = p.viFrame,
                    iSubType = p.iSubType,
                    iTemplate = p.iTemplate,
                    iFirstPage = p.iFirstPage,
                    iMinute = p.iMinute,
                    iSecond = p.iSecond,
                    dtCreatedOn = p.dtCreatedOn,
                    dtLastUpdate = p.dtLastUpdate,
                    iSignQuiz = p.iSignQuiz,
                    iChatbot = p.iChatbot,
                }).ToListAsync();

            return Ok(pages);
        }

        // GET: api/page/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<PageDto>> GetPage(int id)
        {
            var p = await _context.Pages.FindAsync(id);
            if (p == null) return NotFound();

            return Ok(new PageDto
            {
                PageId = p.PageId,
                ChapterId = p.ChapterId,
                vPageTitle = p.vPageTitle,
                iOrder = p.iOrder,
                nContent = p.nContent,
                viFrame = p.viFrame,
                iSubType = p.iSubType,
                iTemplate = p.iTemplate,
                iFirstPage = p.iFirstPage,
                iMinute = p.iMinute,
                iSecond = p.iSecond,
                dtCreatedOn = p.dtCreatedOn,
                dtLastUpdate = p.dtLastUpdate,
                iSignQuiz = p.iSignQuiz,
                iChatbot = p.iChatbot,
            });
        }

        // POST: api/page
        [HttpPost]
        public async Task<ActionResult<PageDto>> CreatePage(PageCreateDto dto)
        {
            var now = DateTime.Now;

            var page = new Page
            {
                ChapterId = dto.ChapterId,
                vPageTitle = dto.vPageTitle,
                iOrder = dto.iOrder,
                nContent = dto.nContent,
                viFrame = dto.viFrame,
                iSubType = dto.iSubType,
                iTemplate = dto.iTemplate,
                iFirstPage = dto.iFirstPage,
                iMinute = dto.iMinute,
                iSecond = dto.iSecond,
                iSignQuiz = dto.iSignQuiz,
                iChatbot = dto.iChatbot,
                dtCreatedOn = now,          // server-managed
                dtLastUpdate = now,          // server-managed
            };

            _context.Pages.Add(page);
            await _context.SaveChangesAsync();

            var result = new PageDto
            {
                PageId = page.PageId,
                ChapterId = page.ChapterId,
                vPageTitle = page.vPageTitle,
                iOrder = page.iOrder,
                nContent = page.nContent,
                viFrame = page.viFrame,
                iSubType = page.iSubType,
                iTemplate = page.iTemplate,
                iFirstPage = page.iFirstPage,
                iMinute = page.iMinute,
                iSecond = page.iSecond,
                dtCreatedOn = page.dtCreatedOn,
                dtLastUpdate = page.dtLastUpdate,
                iSignQuiz = page.iSignQuiz,
                iChatbot = page.iChatbot,
            };

            return CreatedAtAction(nameof(GetPage), new { id = page.PageId }, result);
        }

        // PUT: api/page/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdatePage(int id, PageUpdateDto dto)
        {
            var page = await _context.Pages.FindAsync(id);
            if (page == null) return NotFound();

            page.ChapterId = dto.ChapterId;
            page.vPageTitle = dto.vPageTitle;
            page.iOrder = dto.iOrder;
            page.nContent = dto.nContent;
            page.viFrame = dto.viFrame;
            page.iSubType = dto.iSubType;
            page.iTemplate = dto.iTemplate;
            page.iFirstPage = dto.iFirstPage;
            page.iMinute = dto.iMinute;
            page.iSecond = dto.iSecond;
            page.iSignQuiz = dto.iSignQuiz;
            page.iChatbot = dto.iChatbot;
            page.dtLastUpdate = DateTime.Now;   // touched on every update

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/page/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletePage(int id)
        {
            var page = await _context.Pages.FindAsync(id);
            if (page == null) return NotFound();

            _context.Pages.Remove(page);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
