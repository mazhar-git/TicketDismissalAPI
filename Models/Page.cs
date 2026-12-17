using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketDismissalAPI.Models
{
    public class Page
    {
        [Key]
        [Column("PageId")]
        public int PageId { get; set; }

        [Column("ChapterId")]
        public int ChapterId { get; set; }

        [Column("vPageTitle")]
        [StringLength(100)]
        public string vPageTitle { get; set; } = "";

        [Column("iOrder")]
        public int iOrder { get; set; }

        [Column("nContent")]
        public string nContent { get; set; } = "";

        [Column("viFrame")]
        [StringLength(500)]
        public string? viFrame { get; set; }

        [Column("iSubType")]
        public int iSubType { get; set; }

        [Column("iTemplate")]
        public int iTemplate { get; set; }

        [Column("iFirstPage")]
        public int iFirstPage { get; set; }

        [Column("iMinute")]
        public int iMinute { get; set; }

        [Column("iSecond")]
        public int iSecond  { get; set; }

        [Column("dtCreatedOn")]
        public DateTime dtCreatedOn { get; set; }

        [Column("dtLastUpdate")]
        public DateTime dtLastUpdate { get; set; }

        [Column("iSignQuiz")]
        public int iSignQuiz { get; set; }

        [Column("iChatbot")]
        public int iChatbot { get; set; }
    }
}
