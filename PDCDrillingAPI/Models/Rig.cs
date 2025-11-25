namespace PDCDrillingAPI.Models
{
    public class Rig
    {
        public int RigId{get; set;}
        public string RigName{get; set;} = string.Empty;
        public string RigType{get; set;} = string.Empty;
        public int Capacity{get; set;}
        public string Status{get; set;} = string.Empty;
        public string? Location{get; set;}

        public ICollection<Well> Wells { get; set; } = new List<Well>();
    }
}