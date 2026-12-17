namespace TicketDismissalAPI.DTO.Course
{
    public class CourseDto
    {
        public int CourseId { get; set; }
        public int iStateId { get; set; }
        public string vCourseName { get; set; }
        public string nDescription { get; set; }
        public decimal mRetailFee { get; set; }
        public decimal mDiscountFee { get; set; }
        public bool bIsActive { get; set; }
    }
}
