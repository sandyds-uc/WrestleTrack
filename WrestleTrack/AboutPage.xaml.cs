using Microsoft.Maui.ApplicationModel;

namespace WrestleTrack;

public partial class AboutPage : ContentPage // About page class
{
	public AboutPage()
	{
		InitializeComponent();
	}
    private async void OnContactEmailTapped(object sender, TappedEventArgs e) // email tapped event
    {
        await Launcher.Default.OpenAsync("mailto:suport.wrestleTrack@gmail.com"); // open email
    }
}