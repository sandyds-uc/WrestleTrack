using WrestleTrack.Data;

namespace WrestleTrack;

public partial class AdvancedStatsPage : ContentPage // stats page class
{
    private bool isSeasonView = true; // start with season toggle
	public AdvancedStatsPage() // constructor
	{
		InitializeComponent();
	}
    protected override async void OnAppearing() // when page loads
    {
        base.OnAppearing(); 
        StatsViewLabel.Text = isSeasonView ? "Viewing: Season Stats" : "Viewing Career Stats"; // determine the stats label season or career
        await LoadAdvancedStats(); // load the appropriate stats
    }
    private async void OnSeasonStatsClicked(object sender, EventArgs e) // season toggle
    {
        isSeasonView = true;
        SeasonStatsButton.BackgroundColor = Colors.LightGray; // dictate colors
        CareerStatsButton.BackgroundColor = Colors.Transparent;
        StatsViewLabel.Text = "Viewing: Season Stats"; // dictate label
        await LoadAdvancedStats(); // load appropriate stats
    }
    private async void OnCareerStatsClicked(object sender, EventArgs e) // career toggle
    {
        isSeasonView = false;
        CareerStatsButton.BackgroundColor = Colors.LightGray; // dictate colors
        SeasonStatsButton.BackgroundColor = Colors.Transparent;
        StatsViewLabel.Text = "Viewing: Career Stats"; // dictate label
        await LoadAdvancedStats(); // load appropriate stats
    }
    private async Task LoadAdvancedStats() // stats logic
    {
        var database = new DatabaseService(); 
        var matches = await database.GetMatchLogsAsync();
        var trainingLogs = await database.GetTrainingLogsAsync(); 
        var goalReviews = await database.GetActualGoalReviewLogsAsync();

// ***************************************************************************************************************************************************************************
        DateTime seasonStart = new DateTime(DateTime.Today.Month >= 11 ? DateTime.Today.Year : DateTime.Today.Year - 1, 11, 1); // season starts 11/1, check this later
// ***************************************************************************************************************************************************************************

        if (isSeasonView) // filter stats for season 
        {
            matches = matches.Where(m => m.Date >= seasonStart).ToList();
            trainingLogs = trainingLogs.Where(t => t.Date >= seasonStart).ToList();
            goalReviews = goalReviews.Where(g => g.Date >= seasonStart).ToList();
        }
        string bestWin = "N/A"; 
        string qualityWinCounts = "N/A";
        var qualityWins = matches.Where(m => m.QualityWin && m.Result == "Win" && !string.IsNullOrWhiteSpace(m.QualityWinLevel)).ToList();
        if (qualityWins.Any()) // order to determine the best quality wins
        {
            var rankOrder = new List<string>
            {
                "Olympian",
                "NCAA Champion",
                "NCAA All-American",
                "NCAA Qualifier",
                "State Champion",
                "State Placer",
                "State Qualifier"
            };
            var bestLevel = rankOrder.FirstOrDefault(level => qualityWins.Any(w => w.QualityWinLevel == level)); // return first of the same quality level
            if (bestLevel != null) // if there is a quality win, count # of wins against the same level
            {
                int bestCount = qualityWins.Count(w => w.QualityWinLevel == bestLevel);
                bestWin = $"{bestLevel} x{bestCount}";
            }
            qualityWinCounts = string.Join(", ", qualityWins.GroupBy(w => w.QualityWinLevel).OrderBy(g => rankOrder.IndexOf(g.Key)).Select(g => $"{g.Key} x{g.Count()}")); // string for quality wins
        }
        int totalMatches = matches.Count;
        double totalPracticeHours = trainingLogs.Sum(t => t.PracticeHours);
        double totalCardio = trainingLogs.Sum(t => t.CardioMinutes);
        double totalStrength = trainingLogs.Sum(t => t.StrengthMinutes);
        double totalMental = trainingLogs.Sum(t => t.MentalMinutes);
        int totalGoalReviews = goalReviews.Count;
        int nutritionDays = trainingLogs.Count;
        int nutritionSuccess = trainingLogs.Count(t => t.NutritionCompleted);
        double nutritionPercent = nutritionDays > 0 ? (nutritionSuccess / (double)nutritionDays) * 100 : 0; // nutrition checked per training log
        int wins = matches.Count(m => m.Result == "Win");
        int losses = matches.Count(m => m.Result == "Loss");
        int ties = matches.Count(m => m.Result == "Tie");
        RecordLabel.Text = $"Record: {wins}-{losses}-{ties}";
        int decidedMatches = wins + losses; // matches not counting forfeits for winning percent calculation
        int pins = matches.Count(m => m.Result == "Win" && m.Method == "Fall");
        int forfeits = matches.Count(m => m.Result == "Win" && m.Method == "Forfeit");
        int techs = matches.Count(m => m.Result == "Win" && m.Method == "Technical Fall");
        int majors = matches.Count(m => m.Result == "Win" && m.Method == "Major Decision");
        int decisions = matches.Count(m => m.Result == "Win" && m.Method == "Decision");
        int bonusWins = matches.Count(m => m.Result == "Win" && (m.Method == "Major Decision" || m.Method == "Technical Fall" || m.Method == "Fall" || m.Method == "Forfeit"));
        int teamPoints = (pins * 6) + (forfeits * 6) + (techs * 5) + (majors * 4) + (decisions * 3);
        int improvedMatches = matches.Count(m => m.Improved);
        int championshipMatches = matches.Count(m => m.MatchType == "Championship");
        int stateNationalMatches = matches.Count(m => m.MatchType == "State" || m.MatchType == "National");
        int pressureMatches = matches.Count(m => m.MatchType == "Semifinal" || m.MatchType == "Placement Match" || m.MatchType == "Blood Round");
        int totalTakedowns = matches.Sum(m => m.Takedowns ?? 0);
        int totalEscapes = matches.Sum(m => m.Escapes ?? 0);
        int totalRidingTime = matches.Sum(m => m.RidingTimeSeconds ?? 0);
        double winRate = decidedMatches > 0 ? (wins / (double)decidedMatches) * 100 : 0;
        double pinRate = totalMatches > 0 ? (pins / (double)totalMatches) * 100 : 0; // not sure if losses and forfeits should factor in here
        double averageTakedowns = totalMatches > 0 ? totalTakedowns / (double)totalMatches : 0;
        double averageEscapes = totalMatches > 0 ? totalEscapes / (double)totalMatches : 0;
        double averageRideTime = totalMatches > 0 ? totalRidingTime / (double)totalMatches : 0;
        double averageTeamPoints = totalMatches > 0 ? teamPoints / (double)totalMatches : 0;
        double bonusWinRate = wins > 0 ? (bonusWins / (double)wins) * 100 : 0; // bonus win only counts against wins not overall matches
        TeamPointsLabel.Text = $"Team Points: {teamPoints}";
        PinsLabel.Text = $"Pins: {pins}";
        ForfeitsLabel.Text = $"Forfeits: {forfeits}";
        TechFallsLabel.Text = $"Technical Falls: {techs}";
        MajorDecisionsLabel.Text = $"Major Decisions: {majors}";
        DecisionsLabel.Text = $"Decisions: {decisions}";
        TakedownsLabel.Text = $"Takedowns: {totalTakedowns}";
        EscapesLabel.Text = $"Escapes: {totalEscapes}";
        RidingTimeLabel.Text = $"Riding Time: {totalRidingTime}";
        AverageTakedownsLabel.Text = $"Avg Takedowns per Match: {averageTakedowns:F1}";
        AverageEscapesLabel.Text = $"Avg Escapes per Match: {averageEscapes:F1}";
        AverageRideTimeLabel.Text = $"Avg Riding Time per Match (sec): {averageRideTime:F1}";
        AverageTeamPointsLabel.Text = $"Avg Team Points per Match: {averageTeamPoints:F1}";
        string viewPrefix = isSeasonView ? "Season" : "Career"; // make toggle part of total match label
        TotalMatchesLabel.Text = $"{viewPrefix} Matches: {totalMatches}";
        WinRateLabel.Text = $"Win Rate: {winRate:F1}%";
        BonusWinRateLabel.Text = $"Bonus Win Rate: {bonusWinRate:F1}%";
        ImprovedMatchesLabel.Text = $"Improved Matches: {improvedMatches}";
        ChampionshipMatchesLabel.Text = $"Championship Matches: {championshipMatches}";
        StateNationalMatchesLabel.Text = $"State/National Matches: {stateNationalMatches}";
        PressureMatchesLabel.Text = $"Pressure Matches: {pressureMatches}";
        PinRateLabel.Text = $"Pin Rate: {pinRate:F1}%";
        BestWinLabel.Text = $"Best Win: {bestWin}";
        QualityWinCountsLabel.Text = $"Quality Wins: {qualityWinCounts}";
        PracticeHoursLabel.Text = $"Practice Hours: {totalPracticeHours:F1}";
        ExtraCardioLabel.Text = $"Extra Cardio (min): {totalCardio}";
        ExtraStrengthLabel.Text = $"Extra Strength (min): {totalStrength}";
        MentalTrainingLabel.Text = $"Mental Training (min): {totalMental}";
        GoalReviewsLabel.Text = $"Goal Reviews: {totalGoalReviews}";
        NutritionPercentLabel.Text = $"Nutrition Success Rate: {nutritionPercent:F1}%";
    }
}