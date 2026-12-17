namespace TicketDismissalAPI.Models
{
    public class State
    {
        public int StateId { get; set; }
        public string vStateName { get; set; }
        public string vCode { get; set; }
        public bool bIsActive { get; set; }
        public bool bDRAvailable { get; set; }
        public decimal mDRPrice { get; set; }
    }
}
