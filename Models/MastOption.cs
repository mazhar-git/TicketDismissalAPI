using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketDismissalAPI.Models
{
    [Table("MastOptions")]
    public class MastOption
    {
        [Key, Column("ID")]
        public int ID { get; set; }

        [Column("vOption")]
        public string vOption { get; set; } = "";

        [Column("vDetail")]
        public string vDetail { get; set; } = "";

        [Column("mPrice")]
        public decimal mPrice { get; set; }

        [Column("iBillItem")]
        public int iBillItem { get; set; }

        [Column("bIsActive")]
        public bool bIsActive { get; set; }
    }
}
