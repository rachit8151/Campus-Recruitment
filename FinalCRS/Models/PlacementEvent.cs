namespace FinalCRS.Models
{
    public class PlacementEvent
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string Role { get; set; }
        public DateTime CreatedDate { get; set; }

        public ICollection<PlacementRound> Rounds { get; set; }
    }
}
