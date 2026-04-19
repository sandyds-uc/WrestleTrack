using WrestleTrack.Data;

namespace WrestleTrack;

public partial class GoalsPage : ContentPage // goals page model
{
	public GoalsPage() // constructor
	{
		InitializeComponent();
	}
    private async void OnSaveGoalsClicked(object sender, EventArgs e) // when save goals button clicked
    {
        if (string.IsNullOrWhiteSpace(ShortTermGoalEditor.Text) || string.IsNullOrWhiteSpace(LongTermGoalEditor.Text)) // don't allow empty goals to be saved
        {
            await DisplayAlert("Error", "Please enter short-term and long-term goals.", "OK");
            return;
        }
        var database = new DatabaseService(); // DB instance
        var goals = new Goals
        {
            ShortTermGoal = ShortTermGoalEditor.Text,
            LongTermGoal = LongTermGoalEditor.Text
        };
        await database.SaveGoalsAsync(goals); // save the goals
        await DisplayAlert("Saved", "Goals saved.", "OK"); // confirm goals to be saved
    }
    protected override async void OnAppearing() // when page loads
    {
        base.OnAppearing();
        var database = new DatabaseService(); // DB instance
        var latestGoals = await database.GetLatestGoalsAsync(); // fetch the mmost recent goals saved
        if (latestGoals != null) // if no goals are saved, keep empty
        {
            ShortTermGoalEditor.Text = latestGoals.ShortTermGoal;
            LongTermGoalEditor.Text = latestGoals.LongTermGoal;
        }
        await UpdateStreakDisplay(); // update goals streak
    }
    private async Task UpdateStreakDisplay() // update the goals streak display
    {
        var database = new DatabaseService(); // DB instance
        var logs = await database.GetActualGoalReviewLogsAsync(); // updated goal review streak reference
        var today = DateTime.Today; // today's date to avoid more than one goal review per day
        int streak = 0;
        var orderedDates = logs.Select(l => l.Date.Date).Distinct().OrderByDescending(d => d).ToList(); // add goal review data to list
        DateTime checkDate = today;
        foreach (var date in orderedDates) // loop through dates in goal review list
        {
            if (date == checkDate) // 
            {
                streak++;
                checkDate = checkDate.AddDays(-1);
            }
            else
            {
                break;
            }
        }
        streak = Math.Min(streak, 5); // cap streak at 5 and then start over
        StreakLabel.Text = streak switch // display on goal streak label depending on how many days the streak has lasted
        {
            0 => "Goal Streak: 0/5",
            1 => "Goal Streak: 1/5 - Good start",
            2 => "Goal Streak: 2/5 - Building consistency",
            3 => "Goal Streak: 3/5 - Strong focus",
            4 => "Goal Streak: 4/5 - Locked in",
            _ => "Goal Streak: 5/5 - Bonus earned"
        };
    }
    private async Task HandleGoalReview() // process goal reviews
    {
        var database = new DatabaseService(); // DB instance
        var logs = await database.GetActualGoalReviewLogsAsync(); // fetch goal review logs
        var today = DateTime.Today;
        if (logs.Any(l => l.Date.Date == today)) return; // if there was already a goal review today do not count another
        int streak = 1;
        var orderedDates = logs.Select(l => l.Date.Date).Distinct().OrderByDescending(d => d).ToList(); // list goal reviews in order
        DateTime checkDate = today.AddDays(-1); // start yesterday
        foreach (var date in orderedDates) // loop through goal review days
        {
            if (date == checkDate)
            {
                streak++;
                checkDate = checkDate.AddDays(-1);
            }
            else
            {
                break;
            }
        }
        bool bonusEarned = streak >= 5; // award bonus at 5 days since improves mental toughness
        var log = new GoalReviewLog
        {
            Date = today,
            BonusAwarded = bonusEarned,
            BonusPoints = bonusEarned ? 0.05 : 0
        };
        await database.SaveGoalReviewLogAsync(log); // save goal review log in DB
        if (bonusEarned) // message to display if bonus point earned for 5 straight days of goal review
        {
            await DisplayAlert("Mental Bonus", "5 Day Goal Review Streak!\n+0.05 Mental Score", "OK");
        }
        await UpdateStreakDisplay(); // update streak display
    }
    private async void OnGoalsReviewedClicked(object sender, EventArgs e) // goals reviewed button
    {
        var database = new DatabaseService(); // new DB instance
        var logs = await database.GetActualGoalReviewLogsAsync(); // fetch goal review data
        var today = DateTime.Today; // note today's date
        if (logs.Any(l => l.Date.Date ==  today)) // if already reviewed goals today let the user know so they don't think they are getting extra points
        {
            await DisplayAlert("Already Logged", "You already reviewed your goals today.", "OK");
            return;
        }
        await HandleGoalReview();
        await DisplayAlert("Logged", "Goals review recorded for today.", "OK"); // confirm goals were reviewed
    }
}