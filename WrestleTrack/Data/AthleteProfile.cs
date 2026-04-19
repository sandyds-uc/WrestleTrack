using SQLite; 

namespace WrestleTrack.Data 
{
    public class AthleteProfile // athlete profile model
    {
        [PrimaryKey, AutoIncrement] // primary key and auto ID
        public int Id { get; set; } 
        public string Name { get; set; } 
        public int Age { get; set; } 
        public string? Grade { get; set; } 
        public double? CurrentWeight { get; set; } 
        public string? TargetWeightClass { get; set; } 
        public string? StyleFocus { get; set; } 
        public string? PrimaryAttacks { get; set; } 
        public string? SchoolTeam { get; set; } 

    }
}