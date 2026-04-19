using WrestleTrack.Data;

namespace WrestleTrack;

public partial class TrophiesPage : ContentPage // accolades page model
{
	public TrophiesPage()
	{
		InitializeComponent(); // constructor
	}
    private async void OnSaveTrophyClicked(object sender, EventArgs e) // when saving an award
    {
        if (string.IsNullOrWhiteSpace(EventNameEntry.Text)) // ensure user cannot save blank information for awards
        {
            await DisplayAlert("Error", "Please enter an event name.", "OK");
            return;
        }
        if (PlacementPicker.SelectedItem == null) // ensure user cannot leave placement blank
        {
            await DisplayAlert("Error", "Please select a placement.", "OK");
            return;
        }
        var database = new DatabaseService(); // DB instance
        var trophy = new TrophyEntry // create new award object
        {
            Date = TrophyDatePicker.Date,
            EventName = EventNameEntry.Text,
            Placement = PlacementPicker.SelectedItem.ToString(),
            WeightClass = WeightClassEntry.Text,
            Notes = TrophyNotesEditor.Text
        };
        await database.SaveTrophyAsync(trophy); // save new award
        await DisplayAlert("Saved", "Accomplishment saved.", "OK"); // let user know award saved then clear fields
        EventNameEntry.Text = string.Empty;
        PlacementPicker.SelectedItem = null;
        WeightClassEntry.Text = string.Empty;
        TrophyDatePicker.Date = DateTime.Today;
        TrophyNotesEditor.Text = string.Empty;
        await LoadTrophies(); // refresh awards list
    }
    private async Task LoadTrophies() // load past awards and quality wins
    {
        var database = new DatabaseService(); // DB instance
        var trophies = await database.GetTrophiesAsync();
        TrophiesView.ItemsSource = trophies.OrderByDescending(t => t.Date).ToList(); // order awards in descending order by date
        var matches = await database.GetMatchLogsAsync();
        var qualityWins = matches.Where(m => m.QualityWin && m.Result == "Win").OrderByDescending(m => m.Date).ToList(); // order quality wins in descending order by date
        BindableLayout.SetItemsSource(QualityWinsLayout, qualityWins);
    }
    protected override async void OnAppearing() // when page loads
    {
        base.OnAppearing();
        await LoadTrophies(); // load past awards and quality wins
    }

    // ********************************************************************ADD EDIT METHOD********************************************************************
    private async void OnDeleteTrophy(object sender, EventArgs e) // when user selects to delete a past award
    {
        var swipeItem = sender as SwipeItem; // swipe action
        var trophy = swipeItem?.BindingContext as TrophyEntry;
        if (trophy == null) return;
        bool confirm = await DisplayAlert("Delete Accomplishment", $"Delete {trophy.EventName} - {trophy.Placement}?", "Yes", "No"); // confirm deletion
        if (!confirm) return;
        var database = new DatabaseService(); // DB instance
        await database.DeleteTrophyAsync(trophy); // delete it from the database
        await LoadTrophies(); // refresh awards
    }
    // *******************************************************************************************************************************************************
    private async void OnTrophySelected(object sender, SelectionChangedEventArgs e) // when selecting an award display the following:
    {
        var trophy = e.CurrentSelection.FirstOrDefault() as TrophyEntry;
        if (trophy == null) return;
        string details = $"Event: {trophy.EventName}\n" +
                         $"Placement: {trophy.Placement}\n" +
                         $"Weight Class: {(!string.IsNullOrWhiteSpace(trophy.WeightClass) ? trophy.WeightClass : "N/A")}\n" +
                         $"Date: {trophy.Date:MMM dd, yyyy}\n\n" +
                         $"Notes: {(!string.IsNullOrWhiteSpace(trophy.Notes) ? trophy.Notes : "None")}";
        await DisplayAlert("Accomplishment Details", details, "OK"); // selecting OK exits the display alert
        TrophiesView.SelectedItem = null;
    }
    private async void OnQualityWinTapped(object sender, TappedEventArgs e) // when clicking a quality win
    {
        var layout = sender as VisualElement;
        var match = layout?.BindingContext as MatchLog; // fetch that match log and if it exists display the following: 
        if (match == null) return;
        string details = $"Date: {match.Date:MMM dd, yyyy}\n" +
                         $"Opponent: {(!string.IsNullOrWhiteSpace(match.OpponentName) ? match.OpponentName : "N/A")}\n" +
                         $"Team: {(!string.IsNullOrWhiteSpace(match.OpponentTeam) ? match.OpponentTeam : "N/A")}\n" +
                         $"Result: {(!string.IsNullOrWhiteSpace(match.Result) ? match.Result : "N/A")}\n" +
                         $"Method: {(!string.IsNullOrWhiteSpace(match.Method) ? match.Method : "N/A")}\n" +
                         $"Match Type: {(!string.IsNullOrWhiteSpace(match.MatchType) ? match.MatchType : "N/A")}\n" +
                         $"Score: {(!string.IsNullOrWhiteSpace(match.Score) ? match.Score : "N/A")}\n" +
                         $"Improved: {(match.Improved ? "Yes" : "No")}\n" +
                         $"Quality Win Level: {(!string.IsNullOrWhiteSpace(match.QualityWinLevel) ? match.QualityWinLevel : "N/A")}\n" +
                         $"Takedowns: {(match.Takedowns.HasValue ? match.Takedowns.ToString() : "0")}\n" +
                         $"Escapes: {(match.Escapes.HasValue ? match.Escapes.ToString() : "0")}\n" +
                         $"Riding Time: {(match.RidingTimeSeconds.HasValue ? match.RidingTimeSeconds + " seconds" : "0 seconds")}\n\n" +
                         $"Did Well:\n{(!string.IsNullOrWhiteSpace(match.DidWell) ? match.DidWell : "None")}\n\n" +
                         $"Improve Next:\n{(!string.IsNullOrWhiteSpace(match.ImproveNext) ? match.ImproveNext : "None")}\n\n" +
                         $"Coach's Feedback:\n{(!string.IsNullOrWhiteSpace(match.CoachFeedback) ? match.CoachFeedback : "None")}";
                await DisplayAlert("Quality Win Details", details, "OK"); // click OK to exit display alert
    }
}