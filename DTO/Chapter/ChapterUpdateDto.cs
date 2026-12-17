namespace TicketDismissalAPI.DTO.Chapter
{
    public class ChapterUpdateDto
    {
        public int ChapterId { get; set; }
        public int CourseId { get; set; }
        public int iSerial { get; set; }
        public string vChapterName { get; set; }
        public int iCorrAns { get; set; }
        public bool bFinalChapter { get; set; }
        public int iFinalExamQues { get; set; }
        public int iChatbot { get; set; }
    }
}
