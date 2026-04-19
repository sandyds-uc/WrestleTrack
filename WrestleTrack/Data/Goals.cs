using SQLite;

namespace WrestleTrack.Data
{
    public class Goals // model for short-term and long-term goals
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string? ShortTermGoal { get; set; }
        public string? LongTermGoal { get; set; }
    }
}
