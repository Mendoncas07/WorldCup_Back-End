

namespace Football.API.Models
{

    public class Competition
    {
        public Guid Id {get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Category { get; set; }
        public string Format { get; set; }
        public string Frequency { get; set; }
        public string Organizer { get; set; }
        

    }
}
