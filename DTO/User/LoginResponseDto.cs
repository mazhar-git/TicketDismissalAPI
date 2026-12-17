namespace TicketDismissalAPI.DTO.User
{
    public class LoginResponseDto
    {
        public string Token { get; set; }
        public int UserId { get; set; }
        public string vName { get; set; }
        public int vRoleID { get; set; }
        public string vUserName { get; set; }
        public string? nPhoneNo { get; set; }
        public bool bIsActive { get; set; }
    }
}
