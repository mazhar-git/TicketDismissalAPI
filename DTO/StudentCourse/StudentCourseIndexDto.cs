namespace TicketDismissalAPI.DTO.StudentCourse
{
    public class StudentCourseIndexDto
    {
        public int StudentCourseId { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; } = "";
        public string? IntroVideo { get; set; }
        public int? ProgressPercent { get; set; }
        public List<ChapterIndexDto> Chapters { get; set; } = [];
    }

    public class ChapterIndexDto
    {
        public int ChapterId { get; set; }
        public int iSerial { get; set; }
        public string ChapterName { get; set; } = "";
        public bool IsFinalChapter { get; set; }
        public string Duration { get; set; } = "00:00";
        public List<PageIndexDto> Pages { get; set; } = [];
    }

    public class PageIndexDto
    {
        public int PageId { get; set; }
        public string Title { get; set; } = "";
        public int Order { get; set; }
        public int DurationMinutes { get; set; }
        public int DurationSeconds { get; set; }
        public string Duration { get; set; } = "00:00";
    }
}
