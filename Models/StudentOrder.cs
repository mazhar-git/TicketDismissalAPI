using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketDismissalAPI.Models
{
    public class StudentOrder
    {
        public int OrderId { get; set; }

        public int StudentCourseId { get; set; }
 
        public DateTime dtDate { get; set; }
    }
}
