using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketDismissalAPI.Data;
using TicketDismissalAPI.DTO.Chapter;
using TicketDismissalAPI.Models;

namespace TicketDismissalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "Admin")]
    public class ChapterController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ChapterController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/chapter
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ChapterDto>>> GetChapters()
        {
            var chapters = await _context.Chapters
                .OrderBy(c => c.CourseId)
                .ThenBy(c => c.iSerial)
                .Select(c => new ChapterDto
                {
                    ChapterId = c.ChapterId,
                    CourseId = c.CourseId,
                    iSerial = c.iSerial,
                    vChapterName = c.vChapterName,
                    iCorrAns = c.iCorrAns,
                    bFinalChapter = c.bFinalChapter,
                    iFinalExamQues = c.iFinalExamQues,
                    iChatbot = c.iChatbot,
                }).ToListAsync();

            return Ok(chapters);
        }

        // GET: api/chapter/byCourse/5
        [HttpGet("byCourse/{courseId:int}")]
        public async Task<ActionResult<IEnumerable<ChapterDto>>> GetChaptersByCourse(int courseId)
        {
            var chapters = await _context.Chapters
                .Where(c => c.CourseId == courseId)
                .OrderBy(c => c.iSerial)
                .Select(c => new ChapterDto
                {
                    ChapterId = c.ChapterId,
                    CourseId = c.CourseId,
                    iSerial = c.iSerial,
                    vChapterName = c.vChapterName,
                    iCorrAns = c.iCorrAns,
                    bFinalChapter = c.bFinalChapter,
                    iFinalExamQues = c.iFinalExamQues,
                    iChatbot = c.iChatbot,
                }).ToListAsync();

            return Ok(chapters);
        }

        // GET: api/chapter/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ChapterDto>> GetChapter(int id)
        {
            var c = await _context.Chapters.FindAsync(id);
            if (c == null) return NotFound();

            return Ok(new ChapterDto
            {
                ChapterId = c.ChapterId,
                CourseId = c.CourseId,
                iSerial = c.iSerial,
                vChapterName = c.vChapterName,
                iCorrAns = c.iCorrAns,
                bFinalChapter = c.bFinalChapter,
                iFinalExamQues = c.iFinalExamQues,
                iChatbot = c.iChatbot,
            });
        }

        // POST: api/chapter
        [HttpPost]
        public async Task<ActionResult<ChapterDto>> CreateChapter(ChapterCreateDto dto)
        {
            var chapter = new Chapter
            {
                CourseId = dto.CourseId,
                iSerial = dto.iSerial,
                vChapterName = dto.vChapterName,
                iCorrAns = dto.iCorrAns,
                bFinalChapter = dto.bFinalChapter,
                iFinalExamQues = dto.iFinalExamQues,
                iChatbot = dto.iChatbot,
            };

            _context.Chapters.Add(chapter);
            await _context.SaveChangesAsync();

            var result = new ChapterDto
            {
                ChapterId = chapter.ChapterId,
                CourseId = chapter.CourseId,
                iSerial = chapter.iSerial,
                vChapterName = chapter.vChapterName,
                iCorrAns = chapter.iCorrAns,
                bFinalChapter = chapter.bFinalChapter,
                iFinalExamQues = chapter.iFinalExamQues,
                iChatbot = chapter.iChatbot,
            };

            return CreatedAtAction(nameof(GetChapter), new { id = chapter.ChapterId }, result);
        }

        // PUT: api/chapter/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateChapter(int id, ChapterCreateDto dto)
        {
            var chapter = await _context.Chapters.FindAsync(id);
            if (chapter == null) return NotFound();

            chapter.CourseId = dto.CourseId;
            chapter.iSerial = dto.iSerial;
            chapter.vChapterName = dto.vChapterName;
            chapter.iCorrAns = dto.iCorrAns;
            chapter.bFinalChapter = dto.bFinalChapter;
            chapter.iFinalExamQues = dto.iFinalExamQues;
            chapter.iChatbot = dto.iChatbot;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/chapter/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteChapter(int id)
        {
            var chapter = await _context.Chapters.FindAsync(id);
            if (chapter == null) return NotFound();

            // remove dependent pages first
            var pages = await _context.Pages.Where(p => p.ChapterId == id).ToListAsync();
            _context.Pages.RemoveRange(pages);

            _context.Chapters.Remove(chapter);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
