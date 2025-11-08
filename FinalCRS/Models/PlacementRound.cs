namespace FinalCRS.Models
{
    public class PlacementRound
    {
        public int Id { get; set; }
        public int PlacementEventId { get; set; }
        public string RoundName { get; set; }
        public string Description { get; set; }
        public DateTime ScheduledDateTime { get; set; }

        public PlacementEvent PlacementEvent { get; set; }
        public List<StudentRoundSelection> SelectedStudents { get; set; }
        //public List<StudentRoundSelection> StudentRoundSelections { get; set; }

        public string RoundStatus { get; set; } = "Pending";
        public DateTime RoundDate { get; internal set; }
        public int Sequence { get; internal set; }
        //public DateTime RoundDate { get; internal set; }
        //public string RoundStatus { get; internal set; }
    }
}
