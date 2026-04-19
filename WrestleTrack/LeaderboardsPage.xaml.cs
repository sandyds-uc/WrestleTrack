using WrestleTrack.Data;

namespace WrestleTrack;

public partial class LeaderboardsPage : ContentPage // leaderboard model
{
    private bool isWeeklyView = true; // start with weekly view
    private bool isSeasonView = false;

	public LeaderboardsPage() // constructor
	{
		InitializeComponent();
	}
    protected override async void OnAppearing() // when page loads
    {
        base.OnAppearing();
        if (isWeeklyView) // if weekly view select colors
        {
            WeeklyButton.BackgroundColor = Colors.LightGray;
            SeasonButton.BackgroundColor = Colors.Transparent;
            LifetimeButton.BackgroundColor = Colors.Transparent;
        }
        else if (isSeasonView) // if season view select colors
        {
            WeeklyButton.BackgroundColor = Colors.Transparent;
            SeasonButton.BackgroundColor = Colors.LightGray;
            LifetimeButton.BackgroundColor = Colors.Transparent;

        }
        else // if lifetime view select colors for buttons
        {
            WeeklyButton.BackgroundColor = Colors.Transparent;
            SeasonButton.BackgroundColor = Colors.Transparent;
            LifetimeButton.BackgroundColor = Colors.LightGray;
        }
        await LoadLeaderboardStats();
    }
    private async void OnWeeklyClicked(object sender, EventArgs e) // when weekly view is clicked set variable for stats and colors
    {
        isWeeklyView = true;
        isSeasonView = false;
        WeeklyButton.BackgroundColor = Colors.LightGray;
        SeasonButton.BackgroundColor= Colors.Transparent;
        LifetimeButton.BackgroundColor = Colors.Transparent;
        await LoadLeaderboardStats();
    }
    private async void OnSeasonClicked(object sender, EventArgs e) // when season view is clicked set variable for stats and colors
    {
        isWeeklyView = false;
        isSeasonView = true;
        SeasonButton.BackgroundColor = Colors.LightGray;
        WeeklyButton.BackgroundColor = Colors.Transparent;
        LifetimeButton.BackgroundColor = Colors.Transparent;
        await LoadLeaderboardStats();
    }
    private async void OnLifetimeClicked(object sender, EventArgs e) // when lifetime view is clicked set variable and colors
    {
        isWeeklyView = false;
        isSeasonView = false;
        LifetimeButton.BackgroundColor = Colors.LightGray;
        SeasonButton.BackgroundColor = Colors.Transparent;
        WeeklyButton.BackgroundColor = Colors.Transparent;
        await LoadLeaderboardStats();
    }
    private async Task LoadLeaderboardStats() // determining the stats to load
    {
        var database = new DatabaseService(); // DB instance to gather all the data
        int streak = await database.GetTrainingStreakAsync();
        double weeklyTraining = await database.GetWeeklyTrainingScoreAsync();
        double weeklyMatches = await database.GetWeeklyMatchScoreAsync();
        double lifetimeTraining = await database.GetLifetimeTrainingScoreAsync();
        double lifetimeMatches = await database.GetLifetimeMatchScoreAsync();
        double weeklyTrophies = await database.GetWeeklyTrophyScoreAsync();
        double lifetimeTrophies = await database.GetLifetimeTrophyScoreAsync();
        WeeklyScoreLabel.Text = $"Weekly Score: {(weeklyTraining + weeklyMatches + weeklyTrophies):F2}"; // overall weekly stats dynamic label
        LifetimeScoreLabel.Text = $"Lifetime Score: {(lifetimeTraining + lifetimeMatches + lifetimeTrophies):F2}"; // overall lifetime dynamic label
        var allTrainingLogs = await database.GetTrainingLogsAsync();
        var allMatchLogs = await database.GetMatchLogsAsync();
        var allTrophies = await database.GetTrophiesAsync();

// ********************************************************************************************************************************************************************
        DateTime seasonStart = new DateTime(DateTime.Today.Month >= 11 ? DateTime.Today.Year : DateTime.Today.Year - 1, 11, 1); // season date starting at 11/1?
// ********************************************************************************************************************************************************************

        var trainingLogs = isWeeklyView ? allTrainingLogs.Where(l => l.Date >= DateTime.Today.AddDays(-7)).ToList() : isSeasonView ? allTrainingLogs.Where(l => l.Date >= seasonStart).ToList() : allTrainingLogs; // set weekly and season dates for weekly logs 
        var matchLogs = isWeeklyView ? allMatchLogs.Where(m => m.Date >= DateTime.Today.AddDays(-7)).ToList() : isSeasonView ? allMatchLogs.Where(m => m.Date >= seasonStart).ToList() : allMatchLogs; // set weekly and season dates for match logs
        var trophies = isWeeklyView ? allTrophies.Where(t => t.Date >= DateTime.Today.AddDays(-7)).ToList() : isSeasonView ? allTrophies.Where(t => t.Date >= seasonStart).ToList() : allTrophies; // set weekly and season dates for accolades
        int totalLogs = trainingLogs.Count;
        int totalMatches = matchLogs.Count;
        int totalTrophies = trophies.Count;
        var profile = await database.GetLatestAthleteProfileAsync();
        string athleteName = profile?.Name ?? "You";
        var npcNames = new List<string> // non player characters
        {
            "Olympian",
            "NCAA Champion",
            "NCAA All-American",
            "NCAA Qualifier",
            "State Champion",
            "State Placer",
            "State Qualifier",
            "City Champion",
            "Average",
            "Fish"
        };
        DateTime? firstActivityDate = null;
        var firstTrainingDate = allTrainingLogs.Any() ? allTrainingLogs.Min(l => l.Date.Date) : (DateTime?)null; // find first training date
        var firstMatchDate = allMatchLogs.Any() ? allMatchLogs.Min(m => m.Date.Date) : (DateTime?)null; // find first match date
        if (firstTrainingDate.HasValue && firstMatchDate.HasValue)
            firstActivityDate = firstTrainingDate < firstMatchDate ? firstTrainingDate : firstMatchDate; // if first activity date is a match go with that, if a training session then go with that
        else if (firstTrainingDate.HasValue)
            firstActivityDate = firstTrainingDate;
        else if (firstMatchDate.HasValue)
            firstActivityDate = firstMatchDate;
        int totalDays = firstActivityDate.HasValue ? Math.Max(1, (DateTime.Today - firstActivityDate.Value).Days + 1) : 1; // clock for opponent scores start as of the first log
        int seasonDays = Math.Max(1, (DateTime.Today - seasonStart).Days + 1); // season scores start 11/1. Add all possible days up since for non player character scores
        int currentPeriodDays = isWeeklyView ? 7 : isSeasonView ? seasonDays : totalDays; // calculating non player character scores
        double seasonTraining = trainingLogs.Sum(l => l.PracticeHours + (l.CardioMinutes / 30.0) * 0.20 + (l.StrengthMinutes / 30.0) * 0.20 + (l.MentalMinutes / 10.0) * 0.05 + (l.NutritionCompleted ? 0.01 : 0)); // calculate season training score
        
// **************************************************************************************************************************************************************
        double seasonMatches = matchLogs.Sum(m => // calculate user competition score NEED TO FACTOR IN QUALITY WINS MORE
// **************************************************************************************************************************************************************
        {
            double matchScore = 0;
            if (m.Result == "Win")
                matchScore += 0.25;
            else if (m.Result == "Loss")
                matchScore += 0.14;
            else if (m.Result == "Tie")
                matchScore += 0.17;
            if (m.Result == "Win")
            {
                switch (m.Method)
                {
                    case "Decision":
                        matchScore += 0.03;
                        break;
                    case "Major Decision":
                        matchScore += 0.04;
                        break;
                    case "Technical Fall":
                        matchScore += 0.05;
                        break;
                    case "Fall":
                        matchScore += 0.06;
                        break;
                }
                if (!string.IsNullOrWhiteSpace(m.MatchType)) // factor in type of match bonuses for pressure wins
                {
                    switch (m.MatchType)
                    {
                        case "Championship":
                            matchScore += 0.03;
                            break;
                        case "State":
                        case "National":
                            matchScore += 0.02;
                            break;
                        case "Dual":
                        case "Semifinal":
                        case "Placement Match":
                        case "Blood Round":
                            matchScore += 0.01;
                            break;
                    }
                }
                if (m.Result == "Win" && m.Method != "Forfeit" && m.QualityWin && m.QualityWinLevel != null) // factor in quality win bonuses
                {
                    switch (m.QualityWinLevel)
                    {
                        case "State Qualifier":
                            matchScore += 0.08;
                            break;
                        case "State Placer":
                            matchScore += 0.12;
                            break;
                        case "State Champion":
                            matchScore += 0.18;
                            break;
                        case "NCAA Qualifier":
                            matchScore += 0.14;
                            break;
                        case "NCAA All-American":
                            matchScore += 0.20;
                            break;
                        case "NCAA Champion":
                            matchScore += 0.24;
                            break;
                        case "Olympian":
                            matchScore += 0.30;
                            break;
                    }
                }
            }
            return matchScore;
        });
        double seasonTrophies = trophies.Sum(t => t.Placement switch // awards bonuses
        {
            "1st Place" => 0.08,
            "2nd Place" => 0.07,
            "3rd Place" => 0.06,
            "4th Place" => 0.05,
            "5th Place" => 0.04,
            "6th Place" => 0.03,
            "7th Place" => 0.02,
            "8th Place" => 0.01,
            _ => 0
        });
        double userWorkEthicScore = isWeeklyView ? weeklyTraining : isSeasonView ? seasonTraining : lifetimeTraining; // determine which view is being used
        double rawWeeklyCompetitionScore = weeklyMatches + weeklyTrophies;
        double rawSeasonCompetitionScore = seasonMatches + seasonTrophies;
        double rawLifetimeCompetitionScore = lifetimeMatches + lifetimeTrophies;
        double adjustedWeeklyCompetitionScore = rawWeeklyCompetitionScore;
        int weeklyQualityWins = matchLogs.Count(m => m.Result == "Win" && m.QualityWin && !string.IsNullOrWhiteSpace(m.QualityWinLevel));
        int weeklyEliteMatchTypes = matchLogs.Count(m => m.MatchType == "Championship" || m.MatchType == "State" || m.MatchType == "National" || m.MatchType == "Blood Round");
        if (isWeeklyView)
        {
            adjustedWeeklyCompetitionScore = (weeklyMatches * 0.65) + (weeklyTrophies * 0.40) + (weeklyQualityWins * 0.16) + (weeklyEliteMatchTypes * 0.08); // weighing of weekly competition score
        }
        double userCompetitionScore = isWeeklyView ? adjustedWeeklyCompetitionScore : isSeasonView ? rawSeasonCompetitionScore : rawLifetimeCompetitionScore; // view for competition score
        var workEthicEntries = npcNames.Select(name => new LeaderboardEntry {
            Name = name,
            Score = GetNpcWorkEthicScore(name, currentPeriodDays) // factor number of days into non player character work ethic scores
        }).ToList(); 
        workEthicEntries.Add(new LeaderboardEntry
        {
            Name = athleteName,
            Score = userWorkEthicScore
        }); // add user's work ethic scores
        workEthicEntries = workEthicEntries.OrderByDescending(e => e.Score).ToList(); // order work ethic scores
        for (int i = 0; i < workEthicEntries.Count; i++)
        {
            workEthicEntries[i].Rank = i + 1;
        } // determine work ethic leaderboard order
        WorkEthicLeaderboardView.ItemsSource = workEthicEntries; // source of the data
        var competitionEntries = npcNames.Select(name => new LeaderboardEntry // non player character scores based on current period of days
        {
            Name = name,
            Score = GetNpcCompetitionScore(name, currentPeriodDays)
        }).ToList();
        competitionEntries.Add(new LeaderboardEntry
        {
            Name = athleteName,
            Score = userCompetitionScore
        }); // user's competition scores
        competitionEntries = competitionEntries.OrderByDescending(e => e.Score).ToList(); // order competition scores 
        for (int i = 0; i < competitionEntries.Count; i++)
        {
            competitionEntries[i].Rank = i + 1;
        } // rank competition scores
        CompetitionLeaderboardView.ItemsSource = competitionEntries; // source of the data for competition entries
        string countPrefix = isWeeklyView ? "Weekly" : isSeasonView ? "Season" : "Lifetime"; // use this prefix on the activity counts label

// ****************************************************************************************************************************************************************************************************************
        StreakLabel.Text = $"Current Streak: {streak} days"; // current training streak label, maybe change to current activity log streak since it gets interupted every time there is a match and no training
// ****************************************************************************************************************************************************************************************************************

        ActivityCountsLabel.Text = $"{countPrefix} Logs: {totalLogs} | {countPrefix} Matches: {totalMatches} | {countPrefix} Trophies: {totalTrophies}";
    }
    private double GetNpcWorkEthicScore(string name, int totalDays) // non player character score calculations
    {
        double dailyBase = name switch
        {
            "Olympian" => isWeeklyView ? 3.00 : isSeasonView ? 2.95 : 2.85, // slightly less for season and then lifetime due to breaks/offseason
            "NCAA Champion" => isWeeklyView ? 2.75 : isSeasonView ? 2.70 : 2.60,
            "NCAA All-American" => isWeeklyView ? 2.55 : isSeasonView ? 2.50 : 2.40,
            "NCAA Qualifier" => isWeeklyView ? 2.35 : isSeasonView ? 2.30 : 2.20,
            "State Champion" => isWeeklyView ? 2.20 : isSeasonView ? 2.15 : 2.05,
            "State Placer" => isWeeklyView ? 2.05 : isSeasonView ? 2.00 : 1.90,
            "State Qualifier" => isWeeklyView ? 1.85 : isSeasonView ? 1.80 : 1.70,
            "City Champion" => isWeeklyView ? 1.55 : isSeasonView ? 1.50 : 1.40,
            "Average" => isWeeklyView ? 1.20 : isSeasonView ? 1.15 : 1.05,
            "Fish" => isWeeklyView ? 0.90 : isSeasonView ? 0.85 : 0.75,
            _ => 1.00,
        };
        var random = new Random(name.GetHashCode() + totalDays); // gives a random value
        double bonus = random.NextDouble() * dailyBase * 0.06; // ensures the bonus is alwasy between 1 and 0
        if (isWeeklyView)
            return Math.Round((dailyBase + bonus) * 7, 2); // for weekly view base + bonus times 7 days with 2 decimal places
        return Math.Round((dailyBase + bonus) * totalDays, 2); // for overall points
    }
    private double GetNpcCompetitionScore(string name, int totalDays)
    {
        double periodBase = name switch
        {
            "Olympian" => isWeeklyView ? 1.60 : isSeasonView ? 1.55 : 1.45, // weekly is the highest due to breaks and the offseason
            "NCAA Champion" => isWeeklyView ? 1.45 : isSeasonView ? 1.40 : 1.30,
            "NCAA All-American" => isWeeklyView ? 1.30 : isSeasonView ? 1.25 : 1.15,
            "NCAA Qualifier" => isWeeklyView ? 1.20 : isSeasonView ? 1.15 : 1.05,
            "State Champion" => isWeeklyView ? 1.10 : isSeasonView ? 1.05 : 0.95,
            "State Placer" => isWeeklyView ? 1.00 : isSeasonView ? 0.95 : 0.85,
            "State Qualifier" => isWeeklyView ? 0.90 : isSeasonView ? 0.85 : 0.75,
            "City Champion" => isWeeklyView ? 0.75 : isSeasonView ? 0.70 : 0.60,
            "Average" => isWeeklyView ? 0.60 : isSeasonView ? 0.55 : 0.50,
            "Fish" => isWeeklyView ? 0.45 : isSeasonView ? 0.40 : 0.35,
            _ => 0.60,
        };
        var random = new Random((name + "comp").GetHashCode() + totalDays); // ensures a random unique value
        double variance = (random.NextDouble() - 0.5) * 0.06; // ensures some variation
        double score = periodBase + variance; // base score added with a variation
        if (isWeeklyView)
            return Math.Round(Math.Max(0.05, score), 2); // score used as is with a minimum of 0.05  and two decimal places for weekly score
        if (isSeasonView)
            return Math.Round(Math.Max(0.10, score * Math.Max(1, totalDays / 18.0)), 2); // scale by blocks of 18, minimum is 0.10 and 2 decimal places
        return Math.Round(Math.Max(0.20, score * Math.Max(1, totalDays / 28.0)), 2); // scale by 28 days for career, minimum 0.20, and 2 decimals
    }
}