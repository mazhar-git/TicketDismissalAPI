namespace TicketDismissalAPI.DTO.Student
{
    public class StudentDto
    {
        public int StudentId { get; set; }
        public string nEmail { get; set; }
        public string vFirstName { get; set; }
        public string vMiddleInitial { get; set; }
        public string vLastName { get; set; }
        public string vSuffix { get; set; }
        public DateTime dtRegistration { get; set; }
        public bool bIsActive { get; set; }
        public bool bIsLocked { get; set; }
        public string vLockDesc { get; set; }
        public int iLockFix { get; set; }
        public bool bPassChanged { get; set; }
        public bool bEmailVerified { get; set; }
        public int iStudentTheme { get; set; }

        // deliberately omitted: nPassword, vMachineID, vIPAddr
    }
}
