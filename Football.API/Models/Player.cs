namespace Football.API.Models
{
    public class Player
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Date { get; set; }
        public string Nationality { get; set; }
        public string Position { get; set; }
        public Guid ClubId { get; set; }
        public Club Club { get; set; }
        
    }
}
