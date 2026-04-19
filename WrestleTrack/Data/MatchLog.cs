using SQLite;

namespace WrestleTrack.Data
{
    public class MatchLog // model for match logs
    {
        [PrimaryKey, AutoIncrement] // Primary key, auto ID
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string? OpponentName { get; set; }
        public string? OpponentTeam { get; set; }
        public string Result { get; set; }
        public string Method { get; set; }
        public string? MatchType { get; set; }
        public string? Score { get; set; }
        public bool Improved { get; set; }
        public bool QualityWin { get; set; }
        public string? QualityWinLevel { get; set; }
        public int? Takedowns { get; set; }
        public int? Escapes { get; set; }
        public int? RidingTimeSeconds { get; set; }
        public string? DidWell { get; set; }
        public string? ImproveNext { get; set; }
        public string? CoachFeedback { get; set; }
        [Ignore]
        public string QualityWinSummary => QualityWin && QualityWinLevel != null ? $"Defeated {QualityWinLevel}" : string.Empty; // quality win text formatted
        public string Summary // summary of match
        {
            get
            {
                var parts = new List<string>();
                if (QualityWin)
                    parts.Add("QUALITY WIN");
                if (!string.IsNullOrEmpty(OpponentName))
                    parts.Add(OpponentName);
                parts.Add(Result);
                if (!string.IsNullOrWhiteSpace(Method))
                    parts.Add(Method);
                return string.Join(" | ", parts); // formatted summary
            }
        }
    }
}