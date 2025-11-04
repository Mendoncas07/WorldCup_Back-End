using Football.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Football.API.Data
{
    public class FootballDbContext : DbContext
    {

        public FootballDbContext(DbContextOptions options) : base(options)
        { 
        }

        public DbSet<Club> Clubs { get; set; }

        public DbSet<Player> Players { get; set; }
        public DbSet<Competition> Competitions { get; set; }    
    }
}
