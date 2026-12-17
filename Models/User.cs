namespace TicketDismissalAPI.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string vName { get; set; }
        public int vRoleID { get; set; }
        public string vUserName { get; set; }
        public string nPassword { get; set; } // ⚠️ Should be hashed, not plain text
        public string vEmail { get; set; }    
        public string nPhoneNo { get; set; }
        public bool bIsSuperAdmin { get; set; }
        public string? nCode { get; set; }
        public bool bIsActive { get; set; }
    }
}
