using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketDismissalAPI.Models
{
    [Table("StudentCourse")]
    public class StudentCourse
    {
        [Key]
        public int StudentCourseId { get; set; }

        public int StudentId { get; set; }
        public int CourseId { get; set; }

        public int iStatus { get; set; }
        public bool bIsPaid { get; set; }

        public string? vShipAddr { get; set; }
        public string? vShipAppSuit { get; set; }
        public string? vShipCity { get; set; }
        public int? iShipState { get; set; }
        public string? vShipZip { get; set; }

        public string? vBillAddr { get; set; }
        public string? vBillAppSuit { get; set; }
        public string? vBillCity { get; set; }
        public int? iBillState { get; set; }
        public string? vBillZip { get; set; }

        public string? vPhoneNum1 { get; set; }
        public string? vPhoneNum2 { get; set; }

        public string? vDrivingLicNum { get; set; }
        public int? iDrivingLicState { get; set; }
        public string? vLicensePlate { get; set; }
        public DateTime? dtDOB { get; set; }
        public string? cGender { get; set; }
        public string? vEyeColour { get; set; }
        public string? vSSN { get; set; }
        public string? vAuditNum { get; set; }
        public string? vTicketNum { get; set; }

        public int? iCounty { get; set; }
        public int? iCourt { get; set; }
        public int? iDelivery { get; set; }          // DB typo preserved
        public int? iDrivingRec { get; set; }

        public bool bRushProcessing { get; set; }
        public bool bEmailConfirm { get; set; }
        public bool bAudioRead { get; set; }
        public bool bIsUpgraded { get; set; }
        public DateTime dtRegistered { get; set; }
        public DateTime? dtCompleted { get; set; }
        public string? vAffiliateCode { get; set; }
        public int? iTryCount { get; set; }
        public int iEditCount { get; set; }
        public DateTime? dtAppliedOn { get; set; }
        public int? iRegType { get; set; }
        public int iPaymentOption { get; set; }
        public int? iProgress { get; set; }
        public int? iReason { get; set; }
        public bool? bSmsSubscribe { get; set; }
        public int iVerifType { get; set; }
        public bool bVideoCourse { get; set; }
        public bool bVideoCourseTry { get; set; }
        public bool bCertificateOnHold { get; set; }
    }
}
