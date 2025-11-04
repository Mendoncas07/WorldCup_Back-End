using System.Text.Json.Serialization;

namespace Football.API.Models
{
    public class Club
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Founding { get; set; }
        public string Nationality { get; set; }
        public string Stadium { get; set; }
        [JsonIgnore]
        public List<Player> Players { get; set; }
        
    }
}
