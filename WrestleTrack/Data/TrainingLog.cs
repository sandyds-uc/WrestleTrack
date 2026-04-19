using SQLite;

namespace WrestleTrack.Data
{
    public class TrainingLog // training log model
    {
        [PrimaryKey, AutoIncrement] // primary key and auto ID
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public double PracticeHours { get; set; }
        public int CardioMinutes { get; set; }
        public int StrengthMinutes { get; set; }
        public int MentalMinutes { get; set; }
        public bool NutritionCompleted { get; set; }
        public string Notes { get; set; }
        public string Summary // summary of the training session
        {
            get
            {
                var parts = new List<string>();
                if (PracticeHours > 0)
                    parts.Add("Practice");
                if (CardioMinutes > 0)
                    parts.Add("Cardio");
                if (StrengthMinutes > 0)
                    parts.Add("Strength");
                if (MentalMinutes > 0)
                    parts.Add("Mental");
                if (NutritionCompleted)
                    parts.Add("Nutrition");
                return parts.Count > 0 ? string.Join(", ", parts) : "No details"; // format the summary and say "No details" if necessary
            }
        }
    }
}
