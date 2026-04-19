using SQLite;

namespace WrestleTrack.Data
{
    public class GoalReviewLog // model for reviewing the user's goal
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public bool BonusAwarded { get; set; } // going to need to see if the bonus was already awarded for the day
        public double BonusPoints { get; set; }
    }
}
