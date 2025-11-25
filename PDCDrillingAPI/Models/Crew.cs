namespace PDCDrillingAPI.Models
{
    public class Crew
    {
        public int CrewId{get; set;}
        public string CrewName{get; set;} = string.Empty;
        public string Position{get; set;} = string.Empty;
        public int Experience{get; set;}
        public string? Certification {get; set;}
        public int? AssignedWellId{get; set;}

        public Well? AssignedWell{get; set;}
    }

}