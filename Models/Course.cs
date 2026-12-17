using System.ComponentModel.DataAnnotations;

namespace TicketDismissalAPI.Models
{
    public class Course
    {
        
        public int CourseId { get; set; }
        public int iStateId { get; set; }
        public string vCourseName { get; set; }
        public string nDescription { get; set; }
        public string nDescription2 { get; set; }
        public decimal mRetailFee { get; set; }
        public decimal mDiscountFee { get; set; }
        public decimal mDuplicatePrice { get; set; }
        public int iPaymentOption { get; set; }
        public int iCertAcct { get; set; }
        public string vCourseProvider { get; set; }
        public string vSchoolClass { get; set; }
        public string vInstructor { get; set; }
        public string vReason { get; set; }
        public bool bOnReview { get; set; }
        public DateTime dtCreatedOn { get; set; }
        public DateTime? dtLastUpdate { get; set; }
        public bool bIsActive { get; set; }
        public bool bShowInMap { get; set; }
        public int iChatbot { get; set; }
        public bool bVideoCourse { get; set; }
        public string vIntroVideo { get; set; }
        public string vFinishVideo { get; set; }
    }
}
