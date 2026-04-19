using WrestleTrack.Data;

namespace WrestleTrack;

public partial class AthleteProfilePage : ContentPage // profile page model
{
	public AthleteProfilePage() // constructor
	{
		InitializeComponent();
	}
    private async void OnSaveProfileClicked(object sender, EventArgs e) // when clicking profile page save button
    {
        if (string.IsNullOrWhiteSpace(NameEntry.Text)) // must enter a name
        {
            await DisplayAlert("Error", "Please enter the athlete name.", "OK");
            return;
        }
        var database = new DatabaseService(); // DB instance
        int age = int.TryParse(AgeEntry.Text, out var a) ? a : 0; // turn age into an integer
        double? currentWeight = double.TryParse(CurrentWeightEntry.Text, out var w) ? w : null; // turn weight into integer
        var profile = new AthleteProfile
        {
            Name = NameEntry.Text ?? "",
            Age = age,
            Grade = GradeEntry.Text,
            CurrentWeight = currentWeight,
            TargetWeightClass = TargetWeightClassEntry.Text,
            StyleFocus = StyleFocusPicker.SelectedItem?.ToString(),
            PrimaryAttacks = PrimaryAttacksEditor.Text ?? "",
            SchoolTeam = SchoolTeamEntry.Text ?? ""
        };
        await database.SaveAthleteProfileAsync(profile); // save to DB
        await DisplayAlert("Saved", "Athlete profile saved.", "OK"); // display altery to confirm saved profile
    }
    private async Task LoadLatestProfile() // load profile data
    {
        var database = new DatabaseService(); // DB instance
        var profile = await database.GetLatestAthleteProfileAsync();
        if (profile == null) return; // load nothing if data for profile is empty
        NameEntry.Text = profile.Name;
        AgeEntry.Text = profile.Age.ToString();
        GradeEntry.Text = profile.Grade;
        CurrentWeightEntry.Text = profile.CurrentWeight?.ToString();
        TargetWeightClassEntry.Text = profile.TargetWeightClass;
        StyleFocusPicker.SelectedItem = profile.StyleFocus;
        PrimaryAttacksEditor.Text = profile.PrimaryAttacks;
        SchoolTeamEntry.Text = profile.SchoolTeam;
    }
    protected override async void OnAppearing() // when loading the page
    {
        base.OnAppearing();
        await LoadLatestProfile(); // load most recent profile data from DB
    }
}