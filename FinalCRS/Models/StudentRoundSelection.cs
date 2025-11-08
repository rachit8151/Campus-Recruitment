namespace FinalCRS.Models
{
    public class StudentRoundSelection
    {
        public int StudentRoundSelectionId { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int RoundId { get; set; }
        public Round Round { get; set; }

        public bool IsSelected { get; set; }
        public string Remarks { get; set; }
        public DateTime SelectionDate { get; set; } = DateTime.Now;
    }


}
