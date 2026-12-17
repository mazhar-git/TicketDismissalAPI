
namespace TicketDismissalAPI.DTO.Page
{
    public class PageDto
    {
        public int PageId { get; set; }
        public int ChapterId { get; set; }
        public string vPageTitle { get; set; }
        public int iOrder { get; set; }
        public string nContent { get; set; }
        public string viFrame { get; set; }
        public int iSubType { get; set; }
        public int iTemplate { get; set; }
        public int iFirstPage { get; set; }
        public int iMinute { get; set; }
        public int iSecond { get; set; }
        public DateTime dtCreatedOn { get; set; }
        public DateTime dtLastUpdate { get; set; }
        public int iSignQuiz { get; set; }
        public int iChatbot { get; set; }
    }
}
