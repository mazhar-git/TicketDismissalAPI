using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketDismissalAPI.Models
{
    public class StudentPayment
    {
        public int PaymentId { get; set; }

        public int StudentCourseId { get; set; }
        public int OrderId { get; set; }
         public string vMaker { get; set; } = "";
         public decimal mAmount { get; set; }
         public DateTime dtPmntDate { get; set; }
         public string vReceipt { get; set; } = "";
        public int iPmntMethod { get; set; }
         public string? vNameOnCard { get; set; }
         public string? vCardName { get; set; }
         public string? vCardNum { get; set; }
         public string? vTranID { get; set; }
        public string vWebPmnt { get; set; } = "";
         public string? vMoneyOrderNum { get; set; }
        public string? vDescription { get; set; }
        public string? vComPostedAt { get; set; }
        public string? vIPAddr { get; set; }
        public int iStatus { get; set; }
        public int? iBillState { get; set; }
        public string? vBillAddr { get; set; }
        public string? vBillAppSuit { get; set; }
        public string? vBillCity { get; set; }
        public string? vBillZip { get; set; }
    }
}
