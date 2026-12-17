using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketDismissalAPI.Models
{
    public class MastBillItem
    {
        
        public int MastBillItemId { get; set; }

        
        public string vText { get; set; } = "";
    }
}
