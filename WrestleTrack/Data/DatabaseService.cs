using SQLite; 
using WrestleTrack.Data;

namespace WrestleTrack.Data;

public class DatabaseService // DB service model
{
    SQLiteAsyncConnection database; 

    public async Task Init() // initialize DB
    {
        if (database != null) return; 
        var databasePath = Path.Combine(FileSystem.AppDataDirectory, "wrestletrack.db"); // DB file path
        database = new SQLiteAsyncConnection(databasePath); 
        await database.CreateTableAsync<TrainingLog>(); 
        await database.CreateTableAsync<MatchLog>(); 
        await database.CreateTableAsync<AthleteProfile>(); 
        await database.CreateTableAsync<Goals>(); 
        await database.CreateTableAsync<GoalReviewLog>(); 
        await database.CreateTableAsync<TrophyEntry>(); 
    }
    public async Task SaveTrainingLogAsync(TrainingLog log) // save training
    {
        await Init(); 
        await database.InsertAsync(log); 
    }
    public async Task<List<TrainingLog>> GetTrainingLogsAsync() // access training logs
    {
        await Init(); 
        return await database.Table<TrainingLog>().ToListAsync(); 
    }
    public async Task DeleteTrainingLogAsync(TrainingLog log) // delete past training log
    {
        await Init(); 
        await database.DeleteAsync(log); 
    }
    public async Task SaveMatchLogAsync(MatchLog log) // save match
    {
        await Init(); 
        await database.InsertAsync(log); 
    }
    public async Task<List<MatchLog>> GetMatchLogsAsync() // access match logs
    {
        await Init(); 
        return await database.Table<MatchLog>().ToListAsync(); 
    }
    public async Task DeleteMatchLogAsync(MatchLog log) // delete match log
    {
        await Init();
        await database.DeleteAsync(log);
    }
    public async Task SaveAthleteProfileAsync(AthleteProfile profile) // save user profile
    {
        await Init();
        await database.InsertAsync(profile);
    }
    public async Task<List<AthleteProfile>> GetAthleteProfilesAsync() // get user profile
    {
        await Init();
        return await database.Table<AthleteProfile>().ToListAsync();
    }
    public async Task DeleteAthleteProfileAsync(AthleteProfile profile) // delete user profile
    {
        await Init();
        await database.DeleteAsync(profile);
    }

    public async Task<double> GetLifetimeTrainingScoreAsync() // lifetime training score
    {
        await Init();
        var logs = await database.Table<TrainingLog>().ToListAsync();
        var goalLogs = await database.Table<GoalReviewLog>().ToListAsync(); 
        double score = 0;
        foreach (var log in logs)
        {
            score += log.PracticeHours; // add practice hours
            score += (log.CardioMinutes / 30.0) * 0.20; // add extra cardio score
            score += (log.StrengthMinutes / 30.0) * 0.20; // add extra strength training score
            score += (log.MentalMinutes / 10.0) * 0.05; // add extra mental exercise score
            if (log.NutritionCompleted) // add small bonus if nutrition goal reached
                score += 0.01;
        }
        score += goalLogs.Where(g => g.BonusPoints == 0.002).Sum(g => g.BonusPoints); // include goal review bonus
        return score;
    }
    public async Task<double> GetWeeklyTrainingScoreAsync() // weekly training score
    {
        await Init();
        var logs = await database.Table<TrainingLog>().ToListAsync();
        var goalLogs = await database.Table<GoalReviewLog>().ToListAsync();
        DateTime weekStart = DateTime.Today.AddDays(-7); // week start
        double score = 0;
        foreach (var log in logs)
        {
            if (log.Date >= weekStart)
            {
                score += log.PracticeHours; // add practice hours to score
                score += (log.CardioMinutes / 30.0) * 0.20; // add extra cardio to score
                score += (log.StrengthMinutes / 30.0) * 0.20; // add extra strength training to score
                score += (log.MentalMinutes / 10.0) * 0.05; // add extra mental work to score
                if (log.NutritionCompleted) // add if nutrition goal reached
                    score += 0.01;
            }
        }
        score += goalLogs.Where(g => g.Date >= weekStart && g.BonusPoints == 0.002).Sum(g => g.BonusPoints); // add goal review bonus if obtained
        return score;
    }
    public async Task<int> GetTrainingStreakAsync() // training streak calculation
    {
        await Init();
        var logs = await database.Table<TrainingLog>().ToListAsync();
        var dates = logs.Select(l => l.Date.Date).Distinct().OrderByDescending(d => d).ToList(); // each training date in descending order
        int streak = 0;
        DateTime checkDate = DateTime.Today; // start today
        foreach (var date in dates)
        {
            if (date == checkDate) // if today
            {
                streak++; 
                checkDate = checkDate.AddDays(-1);
            }
            else if (date == checkDate.AddDays(-1) && streak == 0) // no training today, but had one yesterday
            {
                streak++;
                checkDate = checkDate.AddDays(-2); 
            }
            else
            {
                break;
            }
        }
        return streak;
    }
    public async Task<double> GetLifetimeMatchScoreAsync() // lifetime match score calculation
    {
        await Init();
        var matches = await database.Table<MatchLog>().ToListAsync();
        double score = 0;
        foreach (var match in matches)
        {
            if (match.Result == "Win") // win points
                score += 0.25;
            else if (match.Result == "Loss") // loss points
                score += 0.14;
            else if (match.Result == "Tie") // tie points
                score += 0.17;
            if (match.Result == "Win") // bonus based on type of win
            {
                switch (match.Method)
                {
                    case "Decision":
                        score += 0.03;
                        break;
                    case "Major Decision":
                        score += 0.04;
                        break;
                    case "Technical Fall":
                        score += 0.05;
                        break;
                    case "Fall":
                        score += 0.06;
                        break;
                    case "Forfeit": // minimal individual improvement from forfeit wins even though it helps the team
                        score += 0.00;
                        break;
                }
                if (!string.IsNullOrWhiteSpace(match.MatchType)) // match type bonus wins
                {
                    switch (match.MatchType)
                    {
                        case "Championship":
                            score += 0.03;
                            break;
                        case "State":
                        case "National":
                            score += 0.02;
                            break;
                        case "Dual":
                        case "Semifinal":
                        case "Placement Match":
                        case "Blood Round": // blood round is just as much pressure as semis and non-championship medal bouts.
                            score += 0.01;
                            break;
                    }
                }
                if (match.Result == "Win" && match.Method != "Forfeit" && match.QualityWin && match.QualityWinLevel != null) // quality win bonus
                {
                    switch (match.QualityWinLevel)
                    {
                        case "State Qualifier":
                            score += 0.08;
                            break;
                        case "State Placer":
                            score += 0.12;
                            break;
                        case "State Champion":
                            score += 0.18;
                            break;
                        case "NCAA Qualifier": // most ncaa qualifier are state placers at least and/or state champions
                            score += 0.14;
                            break;
                        case "NCAA All-American":
                            score += 0.20;
                            break;
                        case "NCAA Champion":
                            score += 0.24;
                            break;
                        case "Olympian":
                            score += 0.30;
                            break;
                    }
                }
            }
        }
        return score;
    }
    public async Task<double> GetWeeklyMatchScoreAsync() // weekly competition score calculation
    {
        await Init();
        var matches = await database.Table<MatchLog>().ToListAsync();
        DateTime weekStart = DateTime.Today.AddDays(-7); // week start
        double score = 0;
        foreach (var match in matches)
        {
            if (match.Date >= weekStart) 
            {
                if (match.Result == "Win")
                    score += 0.25;
                else if (match.Result == "Loss")
                    score += 0.14;
                else if (match.Result == "Tie")
                    score += 0.17;
                if (match.Result == "Win") // weekly win bonuses by method
                {
                    switch (match.Method)
                    {
                        case "Decision":
                            score += 0.03;
                            break;
                        case "Major Decision":
                            score += 0.04;
                            break;
                        case "Technical Fall":
                            score += 0.05;
                            break;
                        case "Fall":
                            score += 0.06;
                            break;
                        case "Forfeit":
                            score += 0.00;
                            break;
                    }
                    if (!string.IsNullOrWhiteSpace(match.MatchType)) // type of match bonuses if there was pressure
                    {
                        switch (match.MatchType)
                        {
                            case "Championship":
                                score += 0.03;
                                break;
                            case "State":
                            case "National":
                                score += 0.02;
                                break;
                            case "Dual":
                            case "Semifinal":
                            case "Placement Match":
                            case "Blood Round":
                                score += 0.01;
                                break;
                        }
                    }
                    if (match.Result == "Win" && match.Method != "Forfeit" && match.QualityWin && match.QualityWinLevel != null) // bonus if defeat a quality opponent
                    {
                        switch (match.QualityWinLevel)
                        {
                            case "State Qualifier":
                                score += 0.08;
                                break;
                            case "State Placer":
                                score += 0.12;
                                break;
                            case "State Champion":
                                score += 0.18;
                                break;
                            case "NCAA Qualifier":
                                score += 0.14;
                                break;
                            case "NCAA All-American":
                                score += 0.20;
                                break;
                            case "NCAA Champion":
                                score += 0.24;
                                break;
                            case "Olympian":
                                score += 0.30;
                                break;
                        }
                    }
                }
            }
        }
        return score;
    }
    public async Task<AthleteProfile?> GetLatestAthleteProfileAsync() // get most recent profile data from DB
    {
        await Init();
        return await database.Table<AthleteProfile>().OrderByDescending(p => p.Id).FirstOrDefaultAsync();
    }
    public async Task SaveGoalsAsync(Goals goals) // save goal in DB
    {
        await Init();
        await database.DeleteAllAsync<Goals>();
        await database.InsertAsync(goals);
    }
    public async Task<Goals?> GetLatestGoalsAsync() // get most recent goal from DB
    {
        await Init();
        return await database.Table<Goals>().OrderByDescending(g => g.Id).FirstOrDefaultAsync();
    }
    public async Task SaveGoalReviewLogAsync(GoalReviewLog log) // account for goal reviewed
    {
        await Init();
        await database.InsertAsync(log);
    }
    public async Task<List<GoalReviewLog>> GetGoalReviewLogsAsync() // get all goal related activity
    {
        await Init();
        return await database.Table<GoalReviewLog>().ToListAsync();
    }
    public async Task<List<GoalReviewLog>> GetActualGoalReviewLogsAsync() // filter out training tips from goal reviews
    {
        await Init();
        var logs = await database.Table<GoalReviewLog>().ToListAsync();
        return logs.Where(g => g.BonusPoints != 0.002).ToList();
    }
    public async Task<List<GoalReviewLog>> GetTrainingTipLogsAsync() // bonus for training tip reviews
    {
        await Init();
        var logs = await database.Table<GoalReviewLog>().ToListAsync();
        return logs.Where(g => g.BonusPoints == 0.002).ToList();
    }
    public async Task<GoalReviewLog?> GetLatestGoalReviewLogAsync() // most recent goal review, training tip or actual goal review
    {
        await Init();
        return await database.Table<GoalReviewLog>().OrderByDescending(g => g.Date).FirstOrDefaultAsync();
    }
    public async Task SaveTrophyAsync(TrophyEntry trophy) // save a trophy or award
    {
        await Init();
        await database.InsertAsync(trophy);
    }
    public async Task<List<TrophyEntry>> GetTrophiesAsync() // access trophies or awards from DB
    {
        await Init();
        return await database.Table<TrophyEntry>().OrderByDescending(t => t.Date).ToListAsync();
    }
    public async Task DeleteTrophyAsync(TrophyEntry trophy) // delete a trophy or award
    {
        await Init();
        await database.DeleteAsync(trophy);
    }
    public async Task<double> GetLifetimeTrophyScoreAsync() // add small bonus to score for an award depending on placement
    {
        await Init();
        var trophies = await database.Table<TrophyEntry>().ToListAsync();
        double score = 0;
        foreach (var trophy  in trophies)
        {
            switch (trophy.Placement)
            {
                case "1st Place":
                    score += 0.08;
                    break;
                case "2nd Place":
                    score += 0.07;
                    break;
                case "3rd Place":
                    score += 0.06;
                    break;
                case "4th Place":
                    score += 0.05;
                    break;
                case "5th Place":
                    score += 0.04;
                    break;
                case "6th Place":
                    score += 0.03;
                    break;
                case "7th Place":
                    score += 0.02;
                    break;
                case "8th Place":
                    score += 0.01;
                    break;
            }
        }
        return score;
    }
    public async Task<double> GetWeeklyTrophyScoreAsync() // derive weekly trophy score for weekly competition score
    {
        await Init();
        var trophies = await database.Table<TrophyEntry>().ToListAsync();
        DateTime weekStart = DateTime.Today.AddDays(-7);
        double score = 0;
        foreach (var trophy in trophies)
        {
            if (trophy.Date >= weekStart)
            {
                switch (trophy.Placement)
                {
                    case "1st Place":
                        score += 0.08;
                        break;
                    case "2nd Place":
                        score += 0.07;
                        break;
                    case "3rd Place":
                        score += 0.06;
                        break;
                    case "4th Place":
                        score += 0.05;
                        break;
                    case "5th Place":
                        score += 0.04;
                        break;
                    case "6th Place":
                        score += 0.03;
                        break;
                    case "7th Place":
                        score += 0.02;
                        break;
                    case "8th Place":
                        score += 0.01;
                        break;
                }
            }
        }
        return score;
    }
    public async Task<string> GetBestQualityWinAsync() // method for the best quality win
    {
        await Init();
        var matches = await database.Table<MatchLog>().ToListAsync();
        var qualityWins = matches.Where(m => m.QualityWin && m.Result == "Win" && m.Method != "Forfeit" && m.QualityWinLevel != null).ToList();
        if (!qualityWins.Any()) return "N/A"; // Not available if no quality wins
        var rankOrder = new List<string> // determines best quality win in descending order
        {
            "Olympian",
            "NCAA Champion",
            "NCAA All-American",
// ****************************************************************************************************************************************************************************
            "NCAA Qualifier", // might not be better than state champ. Maybe re-visit this later
// ****************************************************************************************************************************************************************************
            "State Champion",
            "State Placer",
            "State Qualifier"
        };
        var bestLevel = rankOrder.FirstOrDefault(level => qualityWins.Any(w => w.QualityWinLevel == level)); // ID the best level of win
        if (bestLevel == null) return "N/A";
        var bestWins = qualityWins.Where(w => w.QualityWinLevel == bestLevel).OrderByDescending(w => w.Date).ToList(); // descending order of  quality wins of same level
        return $"{bestLevel} x{bestWins.Count}"; // Add number of times defeated opponent of same qualification
    }
    public async Task<string> GetQualityWinCountsAsync() // count of quality wins
    {
        await Init();
        var matches = await database.Table<MatchLog>().ToListAsync(); 
        var qualityWins = matches.Where(m => m.QualityWin && m.Result == "Win" && m.Method != "Forfeit" && m.QualityWinLevel != null).ToList();
        if (!qualityWins.Any()) return "N/A"; // NA if no quality wins
        var grouped = qualityWins.GroupBy(w => w.QualityWinLevel).Select(g => $"{g.Key} x{g.Count()}").ToList(); // count of quality wins and group them
        return string.Join(", ", grouped); 
    }
}