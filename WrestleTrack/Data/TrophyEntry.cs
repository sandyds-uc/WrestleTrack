using SQLite;

namespace WrestleTrack.Data
{
    public class TrophyEntry // trophy or award model
    {
        [PrimaryKey, AutoIncrement] // primary key and auto ID
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string? EventName { get; set; }
        public string? Placement { get; set; }
        public string? WeightClass { get; set; }
        public string? Notes { get; set; }

        [Ignore]
        public string Summary => $"{EventName} - {Placement}"; // format the summary for accolades
    }
}
