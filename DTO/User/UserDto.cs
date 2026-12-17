namespace TicketDismissalAPI.DTO.User
{
    public class UserDto
    {
        public int UserId { get; set; }
        public string vName { get; set; }
        public int vRoleID { get; set; }
        public string vUserName { get; set; }
        public string? nPhoneNo { get; set; }
        public string? vEmail { get; set; } // expose as string instead of varbinary
        public bool bIsSuperAdmin { get; set; }
        public string? nCode { get; set; }
        public bool bIsActive { get; set; }
    }
    
}
