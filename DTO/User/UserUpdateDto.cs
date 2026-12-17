namespace TicketDismissalAPI.DTO.User
{
    public class UserUpdateDto
    {
        public string vName { get; set; } = string.Empty;
        public int vRoleID { get; set; }
        public string vUserName { get; set; } = string.Empty;
        public string? nPhoneNo { get; set; }
        public string? vEmail { get; set; }
        public bool bIsActive { get; set; }
        public string? nPassword { get; set; } // optional
    }
}
