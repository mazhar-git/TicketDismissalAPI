namespace TicketDismissalAPI.DTO.Student
{
    public class StudentCreateDto
    {
        public string nEmail { get; set; }
        public string? nPassword { get; set; }        // optional — admin can set one
        public string vFirstName { get; set; }
        public string vMiddleInitial { get; set; }
        public string vLastName { get; set; }
        public string vSuffix { get; set; }
        public bool bIsActive { get; set; }
        public bool bIsLocked { get; set; }
        public string vLockDesc { get; set; }
        public int iLockFix { get; set; }
        public int iStudentTheme { get; set; }
    }
}
