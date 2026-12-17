namespace TicketDismissalAPI.DTO.StudentOrder
{
    public class StudentOrderDto
    {
        public int OrderId { get; set; }
        public int StudentCourseId { get; set; }
        public DateTime dtDate { get; set; }
        public List<StudentOrderItemDto> items { get; set; } = new();
        public decimal total { get; set; }
    }

    public class StudentOrderItemDto
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int iItemType { get; set; }
        public string itemTypeText { get; set; }   // resolved from MastBillItem
        public int iItemID { get; set; }
        public string vItemText { get; set; }
        public decimal mAmount { get; set; }
    }

    public class StudentOrderItemCreateDto
    {
        public int iItemType { get; set; }
        public int iItemID { get; set; }
        public string vItemText { get; set; }
        public decimal mAmount { get; set; }
    }
}
