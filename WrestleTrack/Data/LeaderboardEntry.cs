namespace WrestleTrack.Data
{
    public class LeaderboardEntry // model for the leaderboards
    {
        public string Name { get; set; } = "";
        public double Score { get; set; }
        public int Rank { get; set; }
        public string DisplayText => $"{Rank}. {Name} - {Score:F2}"; // format the text
    }
}
