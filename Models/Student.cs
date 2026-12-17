using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketDismissalAPI.Models
{
    [Table("Student")]
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Column("nEmail")]
        public string nEmail { get; set; } = "";

        [Column("nPassword")]
        public string nPassword { get; set; } = "";   // never touched by admin CRUD

        [Column("vFirstName")]
        public string vFirstName { get; set; } = "";

        [Column("vMiddleInitial")]
        public string? vMiddleInitial { get; set; }

        [Column("vLastName")]
        public string vLastName { get; set; } = "";

        [Column("dtRegistration")]
        public DateTime dtRegistration { get; set; }

        [Column("bIsActive")]
        public bool bIsActive { get; set; }

        [Column("bIsLocked")]
        public bool bIsLocked { get; set; }

        [Column("vLockDesc")]
        public string? vLockDesc { get; set; }

        [Column("iLockFix")]
        public int iLockFix { get; set; }

        [Column("vMachineID")]
        public string vMachineID { get; set; } = "";

        [Column("bPassChanged")]
        public bool? bPassChanged { get; set; }

        [Column("vSuffix")]
        public string? vSuffix { get; set; }

        [Column("vIPAddr")]
        public string? vIPAddr { get; set; }

        [Column("iStudentTheme")]
        public int iStudentTheme { get; set; }

        [Column("bEmailVerified")]
        public bool bEmailVerified { get; set; }
    }
}
