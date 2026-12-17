namespace TicketDismissalAPI.DTO.User
{
    // Create/Update DTO (input only)
    public class UserCreateDto
    {
        public string vName { get; set; }
        public int vRoleID { get; set; }
        public string vUserName { get; set; }
        public string nPassword { get; set; } // Will be hashed before saving
        public string? nPhoneNo { get; set; }
        public string? vEmail { get; set; }   // accept as string, convert to byte[] in model
        public bool bIsSuperAdmin { get; set; }
        public string? nCode { get; set; }
        public bool bIsActive { get; set; }
    }
}
