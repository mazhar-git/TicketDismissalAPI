using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketDismissalAPI.Models
{
    public class StudentOrderItem
    {
        
        public int OrderItemId { get; set; }

        
        public int OrderId { get; set; }

      
        public int iItemType { get; set; }

        public int iItemID { get; set; }


        public string? vItemText { get; set; }


        public decimal mAmount { get; set; }
    }
}
