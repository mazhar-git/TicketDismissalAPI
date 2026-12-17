using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketDismissalAPI.Models
{
    public class Chapter
    {
                           
        public int ChapterId { get; set; }   // C# property renamed
                
        public int CourseId { get; set; }
       
        public int iSerial { get; set; }

        [Column("vChapterName")]
        [StringLength(100)]
        public string vChapterName { get; set; } = "";

        [Column("iCorrAns")]
        public int iCorrAns { get; set; }

        [Column("bFinalChapter")]
        public bool bFinalChapter { get; set; }

        [Column("iFinalExamQues")]
        public int iFinalExamQues { get; set; }

        [Column("iChatbot")]
        public int iChatbot { get; set; }
    }
}
