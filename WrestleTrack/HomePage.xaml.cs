using WrestleTrack.Data;
using Plugin.LocalNotification; // local notification

namespace WrestleTrack
{
    public partial class HomePage : ContentPage // home page model
    {
        private bool notificationScheduled = false; // local notification variable
        public HomePage() // constructor
        {
            InitializeComponent();
        }
        private void ScheduleDaily8PMNotification() // local notification method
        {
            DateTime notifyTime = DateTime.Today.AddHours(14).AddMinutes(18);
            if (DateTime.Now >= notifyTime)
            {
                notifyTime = notifyTime.AddDays(1);
            }
            var request = new NotificationRequest
            {
                NotificationId = 100,
                Title = "WrestleTrack Reminder",
                Description = "Log today's training, goals, or match activity!",
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = notifyTime,
                    NotifyRepeatInterval = TimeSpan.FromDays(1)
                }
            };
            LocalNotificationCenter.Current.Show(request);
        }
        private async Task LoadScores() // load the scores
        {
            var database = new DatabaseService(); // new DB instance
            double lifetimeTrainingScore = await database.GetLifetimeTrainingScoreAsync();
            double weeklyTrainingScore = await database.GetWeeklyTrainingScoreAsync();
            double lifetimeMatchScore = await database.GetLifetimeMatchScoreAsync();
            double weeklyMatchScore = await database.GetWeeklyMatchScoreAsync();
            int streak = await database.GetTrainingStreakAsync();

// *****************************************************************************************************************************************************************************************************************
            double lifetimeScore = lifetimeTrainingScore + lifetimeMatchScore; // combine work ethic and competition scores into a lifetime training score. It would make sense to do a lifetime score leaderboard        
            double weeklyScore = weeklyTrainingScore + weeklyMatchScore;
// *****************************************************************************************************************************************************************************************************************

            LifetimeScoreLabel.Text = lifetimeScore.ToString("F2");
            WeeklyScoreLabel.Text = weeklyScore.ToString("F2");
            StreakLabel.Text = $"{streak} days";
        }
        protected override async void OnAppearing() // when the page loads
        {
            base.OnAppearing();
            await LoadScores(); // load scores from the database
            if (!notificationScheduled) // local notification
            {
                ScheduleDaily8PMNotification();
                notificationScheduled = true;
            }
        }
        private async void OnAboutClicked(object sender, EventArgs e) // when the about button is clicked
        {
            await Navigation.PushAsync(new AboutPage()); // go to about page and ensure a back button for the About page to go back to the Home Page
        }
    }

}
