namespace PDCDrillingAPI.Models
{
    public class Well
    {
        public int WellId{get; set;}
        public string WellName{get; set;} = string.Empty;
        public string Location{get; set;} = string.Empty;
        public int TargetDepth{get; set;}
        public int CurrentDepth{get; set;}
        public string Status{get; set;} = string.Empty;
        public int? RigId{get; set;}
        public DateTime? StartDate{get; set;}
        public DateTime?CompletionDate{get; set;}

        public Rig? Rig{get; set;}
        public ICollection<Crew> Crews { get; set; } = new List<Crew>();
    }
}