namespace FinalCRS.Models
{
    public class EventAssignment
    {
        public int Id { get; set; }

        public int EventId { get; set; }
        public Event Event { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }

        public string Status { get; set; } // "Pending", "Accepted", "Rejected"
    }

}
