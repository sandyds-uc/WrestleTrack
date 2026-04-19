using WrestleTrack.Data;

namespace WrestleTrack;

public partial class TrainingLogPage : ContentPage // training page model
{
	public TrainingLogPage() // constructor
	{
		InitializeComponent();
	}

    private async void OnSaveTrainingClicked(object sender, EventArgs e) // when save button clicked
    {
        if (!double.TryParse(PracticeEntry.Text, out var practice)) // practice to a number
            practice = 0;
        int cardio = int.TryParse(CardioEntry.Text, out var c) ? c : 0; // cardio to a number
        int strength = int.TryParse(StrengthEntry.Text, out var s) ? s : 0; // strnegth to a number
        int mental = int.TryParse(MentalEntry.Text, out var m) ? m : 0; // mental to a number
        if (practice == 0 && cardio == 0 && strength == 0 && mental == 0 && !NutritionCheckBox.IsChecked && string.IsNullOrWhiteSpace(NotesEditor.Text)) // need to input something to log a training session
        {
            await DisplayAlert("Error", "Please enter at least one detail for training", "OK");
            return;
        }
        var database = new DatabaseService(); // DB instance
        var log = new TrainingLog // training log variable
        {
            Date = TrainingDatePicker.Date,
            PracticeHours = practice,
            CardioMinutes = cardio,
            StrengthMinutes = strength,
            MentalMinutes = mental,
            NutritionCompleted = NutritionCheckBox.IsChecked,
            Notes = NotesEditor.Text
        };
        await database.SaveTrainingLogAsync(log); 
        await DisplayAlert("Saved", "Training session saved.", "OK");
        PracticeEntry.Text = string.Empty; // reset everything
        CardioEntry.Text = string.Empty;
        StrengthEntry.Text = string.Empty;
        MentalEntry.Text = string.Empty;
        NutritionCheckBox.IsChecked = false;
        NotesEditor.Text = string.Empty;
        TrainingDatePicker.Date = DateTime.Today;
        await LoadTrainingHistory();
    }
    private async Task LoadTrainingHistory() // load training history method
    {
        var database = new DatabaseService(); // DB instance
        var logs = await database.GetTrainingLogsAsync(); // access the logs
        TrainingHistoryView.ItemsSource = logs.OrderByDescending(l => l.Date).ToList(); // list past training logs
    }
    protected override async void OnAppearing() // load the training history upon page load
    {
        base.OnAppearing();
        await LoadTrainingHistory();
    }

    // *******************************************************************************************************************************************************
    private async void OnDeleteTraining(object sender, EventArgs e) // delete button. ADD AN EDIT BUTTON LATER
    {
        var swipeItem = sender as SwipeItem;
        var log = swipeItem?.BindingContext as TrainingLog;
        if (log == null) return;
        bool confirm = await DisplayAlert("Delete Training", $"Delete training log from {log.Date:MMM dd, yyyy}?", "Yes", "No"); // confirm delete
        if (!confirm) return;
        var database = new DatabaseService();
        await database.DeleteTrainingLogAsync(log);
        await LoadTrainingHistory();
    }
    // *******************************************************************************************************************************************************

    private async void OnTrainingSelected(object sender, SelectionChangedEventArgs e) // when selecting a past training
    {
        var selected = e.CurrentSelection.FirstOrDefault() as TrainingLog; // show all details of past training
        if (selected == null) return;
        string details = $"Date: {selected.Date:MMM dd, yyyy}\n\n" +
                         $"Practice: {selected.PracticeHours} hrs\n" +
                         $"Cardio: {selected.CardioMinutes} mins\n" +
                         $"Strength: {selected.StrengthMinutes} mins\n" +
                         $"Mental: {selected.MentalMinutes} mins\n" +
                         $"Nutrition: {(selected.NutritionCompleted ? "Yes" : "No")}\n\n" +
                         $"Notes: {(!string.IsNullOrWhiteSpace(selected.Notes) ? selected.Notes : "None")}";
        await DisplayAlert("Training Details", details, "OK");
        TrainingHistoryView.SelectedItem = null;
    }
    private async void OnTrainingTipClicked(object sender, EventArgs e) // when clicking the training tip
    {
        var database = new DatabaseService(); // DB instance
        var logs = await database.GetTrainingTipLogsAsync();
        var today = DateTime.Today;


// ********************************************** MAYBE CHANGE LATER TO STILL SEE THE TRAINING TIP *********************
        if (logs.Any(l => l.Date.Date == today)) // if already looked at the training tip
        {
            await DisplayAlert("Already Viewed", "You already viewed today's training tip.", "OK");
            return;
        }
// *********************************************************************************************************************
        
        var tips = new Dictionary<string, List<string>> // list of possible tips by category
        {
            ["Technique"] = new List<string>
            {
                "Chain attacks together.",
                "Finish every shot with intent.",
                "Keep your elbows in.",
                "Head position wins hand fights.",
                "Control ties before attacking.",
                "Short offense matters.",
                "Reattacks are difficult to overcome.",
                "Setups matter as much as finishes.",
                "Strong hips finish shots.",
                "Clear ties with purpose.",
                "Always be in a good stance.",
                "Hand fighting creates opportunities.",
                "Keep your head up on shots and in scrambles.",
                "Wrestle on your toes.",
                "Attack before your opponent gets comfortable.",
                "A good stance fixes many problems.",
                "Keep moving your feet when finishing",
                "Grip strength helps in all positions.",
                "Do not force bad shots.",
                "Drill your best attacks until they feel automatic.",
                "Good balance prevents easy scores.",
                "Win scrambles by remaining patient.",
                "A hard ride can change a whole match.",
                "Stay dangerous from every position."
            },
            ["Mindset"] = new List<string>
            {
                "You got to believe in yourself.",
                "Stay calm in bad positions.",
                "Have fun.",
                "Trust yourself.",
                "Build confidence through preparation.",
                "Trust the process by focusing on the moment.",
                "Confidence grows from repetition.",
                "Do not let one bad exchange define the match.",
                "Learn from losses without dwelling on the outcome.",
                "Wrestle with urgency, not panic.",
                "Always train with partners better than you when possible.",
                "Focus on position before speed.",
                "Small daily improvements lead to big gains.",
                "Embrace the grind.",
                "Always try to score.",
                "Visualize success.",
                "The goal is to get better every time.",
                "Do the basics better than everyone else.",
                "Score after you score.",
                "Every go matters in practice.",
                "Focus on one small improvement each day.",
                "Good wrestlers react but great wrestlers anticipate.",
                "Keep attacking even after mistakes.",
                "Your habits become your style.",
                "Compete through every whistle.",
                "Short, consistent effort beats random motivation.",
                "Visualize success."
            },
            ["Conditioning"] = new List<string>
            {
                "Conditioning wins the third period.",
                "Push the pace when others fade.",
                "Pressure and pace wear down opponents.",
                "Set the pace.",
                "Recover well so you can train hard again tomorrow.",
                "Train when no one else is.",
                "Stay disciplined when tired.",
                "Make your opponent carry your weight.",
                "Explode on bottom.",
                "Matches are won in the practice room.",
                "Top pressure breaks opponents.",
                "Pressure forward on top.",
                "Motion creates openings.",
                "Condition your pace so opponents can't keep up.",
                "Sprint through finishes, not just setups.",
                "Train your lungs to recover quickly between exchanges.",
                "Push hard in the last 30 seconds of every period.",
                "Exhaust more effort than your opponent.",
                "When you get tired, keep going.",
                "Push yourself."
            }            
        };
        var categories = tips.Keys.ToList(); // save categories
        int categoryIndex = DateTime.Today.DayOfYear % categories.Count; 
        string todaysCategory = categories[categoryIndex]; // pick a category
        var categoryTips = tips[todaysCategory]; // get list of tips in the category
        int tipIndex = Math.Abs(DateTime.Today.DayOfYear * 7) % categoryTips.Count; // number of day of year times sevent within the range of tips
        string todaysTip = categoryTips[tipIndex]; // select the tip
        var log = new GoalReviewLog // new goal review log
        {
            Date = today,
            BonusAwarded = true,
            BonusPoints = 0.002 // bonus for reviewing goal if the streak is reached
        };
        await database.SaveGoalReviewLogAsync(log);
        await DisplayAlert("Training Tip", $"[{todaysCategory}]\n\n\"{todaysTip}\"\n\n+0.002 added", "OK"); // show the tip and let user know about the bonus award for viewing it
    }
}