using WrestleTrack.Data;

namespace WrestleTrack;

public partial class MatchLogPage : ContentPage // match log model
{
	public MatchLogPage() // constructor
	{
		InitializeComponent();
	}
    private void OnQualityWinCheckedChanged(object sender, CheckedChangedEventArgs e) // check if quality win is checked
    {
        QualityWinLevelPicker.IsEnabled = e.Value;
        if (!e.Value)
        {
            QualityWinLevelPicker.SelectedItem = null; // disable selection of quality win if it is not indicated
        }
    }
    private async void OnSaveMatchClicked(object sender, EventArgs e) // when saving a match
    {
        if (ResultPicker.SelectedItem == null) // force input of a result
        {
            await DisplayAlert("Error", "Please select a match result.", "OK");
            return;
        }
        if (MethodPicker.SelectedItem == null) // force input of type of result
        {
            await DisplayAlert("Error", "Please select a match method.", "OK");
            return;
        }
        if (QualityWinCheckBox.IsChecked && ResultPicker.SelectedItem?.ToString() != "Win") // must be a win to select quality win
        {
            await DisplayAlert("Error", "Quality wins can only be marked for wins.", "OK");
            return;
        }
        if (QualityWinCheckBox.IsChecked && QualityWinLevelPicker.SelectedItem == null) // if there is a quality win, must indicate the level of win
        {
            await DisplayAlert("Error", "Please select a quality win level.", "OK");
            return;
        }
        var database = new DatabaseService(); // DB instance
        int? takedowns = int.TryParse(TakedownsEntry.Text, out var t) ? t : null; 
        int? escapes = int.TryParse(EscapesEntry.Text, out var eValue) ? eValue : null;
        int? ridingTime = int.TryParse(RidingTimeEntry.Text, out var r) ? r : null;
        if (!QualityWinCheckBox.IsChecked) // clear quality win picker if quality win is not checked
        {
            QualityWinLevelPicker.SelectedItem = null;
        }
        var match = new MatchLog // cleared match log template
        {
            Date = MatchDatePicker.Date,
            OpponentName = OpponentNameEntry.Text,
            OpponentTeam = OpponentTeamEntry.Text,
            Result = ResultPicker.SelectedItem?.ToString() ?? "",
            Method = MethodPicker.SelectedItem?.ToString() ?? "",
            MatchType = MatchTypePicker.SelectedItem?.ToString(),
            Score = ScoreEntry.Text,
            Improved = ImprovedCheckBox.IsChecked,
            QualityWin = QualityWinCheckBox.IsChecked,
            QualityWinLevel = QualityWinLevelPicker.SelectedItem?.ToString(),
            Takedowns = takedowns,
            Escapes = escapes,
            RidingTimeSeconds = ridingTime,
            DidWell = DidWellEditor.Text,
            ImproveNext = ImproveNextEditor.Text,
            CoachFeedback = CoachFeedbackEditor.Text
        };
        await database.SaveMatchLogAsync(match);
        await DisplayAlert("Saved", "Match log saved.", "OK"); // message to let user know a match was saved
        MatchDatePicker.Date = DateTime.Today;
        OpponentNameEntry.Text = string.Empty;
        OpponentTeamEntry.Text = string.Empty;
        ResultPicker.SelectedItem = null;
        MethodPicker.SelectedItem = null;
        MatchTypePicker.SelectedItem = null;
        ScoreEntry.Text = string.Empty;
        ImprovedCheckBox.IsChecked = false;
        QualityWinCheckBox.IsChecked = false;
        QualityWinLevelPicker.SelectedItem = null;
        QualityWinLevelPicker.IsEnabled = false;
        TakedownsEntry.Text = string.Empty;
        EscapesEntry.Text = string.Empty;
        RidingTimeEntry.Text = string.Empty;
        DidWellEditor.Text = string.Empty;
        ImproveNextEditor.Text = string.Empty;
        CoachFeedbackEditor.Text = string.Empty;
        await LoadMatchHistory();
    }
    private async Task LoadMatchHistory() // match history logs in order by most recent first
    {
        var database = new DatabaseService();
        var matches = await database.GetMatchLogsAsync();
        MatchHistoryView.ItemsSource = matches.OrderByDescending(m => m.Date).ToList();
    }
    protected override async void OnAppearing() // when page loads
    {
        base.OnAppearing();
        await LoadMatchHistory();
    }
    // *******************************************************************************************************************************************
    private async void OnDeleteMatch(object sender, EventArgs e) // method to delete a match. Later add one to edit a match
    {
        var swipeItem = sender as SwipeItem; // swipe
        var match = swipeItem?.BindingContext as MatchLog;
        if (match == null) return;
        bool confirm = await DisplayAlert("Delete Match", $"Delete match vs {match.OpponentName} on {match.Date:MMM dd, yyyy}?", "Yes", "No"); // confirm delete
        if (!confirm) return;
        var database = new DatabaseService();
        await database.DeleteMatchLogAsync(match);
        await LoadMatchHistory();
    }
    // ********************************************************************************************************************************************

    private async void OnMatchSelected(object sender, SelectionChangedEventArgs e) // when a match is selected show all the details that were logged
    {
        var selected = e.CurrentSelection.FirstOrDefault() as MatchLog;
        if (selected == null) return;
        string details = $"Date: {selected.Date:MMM dd, yyyy}\n\n" +
                         $"Opponent: {(!string.IsNullOrWhiteSpace(selected.OpponentName) ? selected.OpponentName : "N/A")}\n" +
                         $"Team: {(!string.IsNullOrWhiteSpace(selected.OpponentTeam) ? selected.OpponentTeam : "N/A")}\n" +
                         $"Result: {selected.Result}\n" +
                         $"Method: {selected.Method}\n" +
                         $"Match Type: {(!string.IsNullOrWhiteSpace(selected.MatchType) ? selected.MatchType : "N/A")}\n" +
                         $"Score: {(!string.IsNullOrWhiteSpace(selected.Score) ? selected.Score : "N/A")}\n" +
                         $"Takedowns: {(selected.Takedowns.HasValue ? selected.Takedowns.ToString() : "0")}\n" +
                         $"Escapes: {(selected.Escapes.HasValue ? selected.Escapes.ToString() : "0")}\n" +
                         $"Riding Time: {(selected.RidingTimeSeconds.HasValue ? selected.RidingTimeSeconds + " seconds" : "0 seconds")}\n\n" +
                         $"Improved: {(selected.Improved ? "Yes" : "No")}\n" +
                         (selected.QualityWin && !string.IsNullOrWhiteSpace(selected.QualityWinLevel)  ? $"Quality Win: {selected.QualityWinLevel}\n\n" : "") +
                         $"Did Well:\n{(!string.IsNullOrWhiteSpace(selected.DidWell) ? selected.DidWell : "None")}\n\n" +
                         $"Improve Next:\n{(!string.IsNullOrWhiteSpace(selected.ImproveNext) ? selected.ImproveNext : "None")}\n\n" +
                         $"Coach's Feedback:\n{(!string.IsNullOrWhiteSpace(selected.CoachFeedback) ? selected.CoachFeedback : "None")}";
        await DisplayAlert("Match Details", details, "OK"); 
        MatchHistoryView.SelectedItem = null;
    }
}