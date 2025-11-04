using Football.API.Data;
using Football.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace Football.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClubsController : Controller
    {
        private readonly FootballDbContext _footballDbContext;
        public ClubsController(FootballDbContext footballDbContext)
        {
            _footballDbContext = footballDbContext;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllClubs()
        {
            var clubs = await _footballDbContext.Clubs.ToListAsync();

            return Ok(clubs);
        }

        [HttpPost]
        public async Task<IActionResult> AddClub([FromBody] Club clubRequest)
        {
            clubRequest.Id = Guid.NewGuid();

            await _footballDbContext.Clubs.AddAsync(clubRequest);
            await _footballDbContext.SaveChangesAsync();

            return Ok(clubRequest);
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetClub([FromRoute] Guid id)
        {
            var club =
                await _footballDbContext.Clubs.FirstOrDefaultAsync(x => x.Id == id);

            if (club == null)
            {
                return NotFound();
            }

            return Ok(club);
        }


        [HttpPut]
        [Route("{id:Guid}")]

        public async Task<IActionResult> UpdateClub([FromRoute] Guid id, Club updateClubRequest)
        {
            var club = await _footballDbContext.Clubs.FindAsync(id);

            if (club == null)
            {
                return NotFound();
            }
            club.Name = updateClubRequest.Name;
            club.Founding = updateClubRequest.Founding;
            club.Nationality = updateClubRequest.Nationality;
            club.Stadium = updateClubRequest.Stadium;

            await _footballDbContext.SaveChangesAsync();
            return Ok(club);

        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> DeleteClub([FromRoute] Guid id)
        {
            var club = await _footballDbContext.Clubs.FindAsync(id);

            if (club == null)
            {
                return NotFound();
            }

            _footballDbContext.Clubs.Remove(club);
            await _footballDbContext.SaveChangesAsync();

            return Ok(club);
        }

    }
}

namespace Football.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class PlayersController : Controller
    {
        private readonly FootballDbContext _footballDbContext;
        public PlayersController(FootballDbContext footballDbContext)
        {
            _footballDbContext = footballDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPlayers()
        {
            var players = await _footballDbContext.Players.ToListAsync();
            return Ok(players);
        }


        [HttpPost]
        public async Task<IActionResult> AddPlayer([FromBody] Player playerRequest)
        {
            playerRequest.Id = Guid.NewGuid();


            await _footballDbContext.Players.AddAsync(playerRequest);
            await _footballDbContext.SaveChangesAsync();

            return Ok(playerRequest);
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetPlayer([FromRoute] Guid id)
        {
            var player =
            await _footballDbContext.Players.Include(x => x.Club).FirstOrDefaultAsync(x => x.Id == id);
            if (player == null)
            {
                return NotFound();
            }

            return Ok(player);
        }

        [HttpPut]
        [Route("{id:Guid}")]

        public async Task<IActionResult> UpdatePlayer([FromRoute] Guid id, Player updatePlayerRequest)
        {
            var player = await _footballDbContext.Players.FindAsync(id);

            if (player == null)
            {
                return NotFound();
            }

            player.Name = updatePlayerRequest.Name;
            player.Date = updatePlayerRequest.Date;
            player.ClubId = updatePlayerRequest.ClubId;
            player.Nationality = updatePlayerRequest.Nationality;
            player.Position = updatePlayerRequest.Position;

            await _footballDbContext.SaveChangesAsync();

            return Ok(player);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> DeletePlayer([FromRoute] Guid id)
        {
            var player = await _footballDbContext.Players.FindAsync(id);

            if (player == null)
            {
                return NotFound();
            }

            _footballDbContext.Players.Remove(player);
            await _footballDbContext.SaveChangesAsync();

            return Ok(player);
        }
    };
    namespace Football.API.Controllers
    {
        [ApiController]
        [Route("api/[controller]")]
        public class CompetitionsController : Controller
        {
            private readonly FootballDbContext _footballDbContext;
            public CompetitionsController(FootballDbContext footballDbContext)
            {
                _footballDbContext = footballDbContext;
            }
            [HttpGet]
            public async Task<IActionResult> GetAllCompetition()
            {
                var competitions = await _footballDbContext.Competitions.ToListAsync();
                return Ok(competitions);
            }

            [HttpPost]
            public async Task<IActionResult> AddCompetition([FromBody] Competition competitionRequest)
            {
               competitionRequest.Id = Guid.NewGuid();


                await _footballDbContext.Competitions.AddAsync(competitionRequest);
                await _footballDbContext.SaveChangesAsync();

                return Ok(competitionRequest);
            }

            [HttpGet]
            [Route("{id:Guid}")]
            public async Task<IActionResult> GetCompetition([FromRoute] Guid Id)
            {
                var competition =
                    await _footballDbContext.Competitions.FirstOrDefaultAsync(x => x.Id == Id);
                if (competition == null)
                {
                    return NotFound();
                }
                return Ok(competition);
            }

            [HttpPut]
            [Route("{id:Guid}")]    
            public async Task<IActionResult> UpdateCompetition([FromRoute] Guid id, Competition updateCompetitionRequest)
            {
                var competition = await _footballDbContext.Competitions.FindAsync(id);
                if (competition == null)
                {
                    return NotFound();
                }
                competition.Name = updateCompetitionRequest.Name;
                competition.Type = updateCompetitionRequest.Type;
                competition.Category = updateCompetitionRequest.Category;
                competition.Format = updateCompetitionRequest.Format;
                competition.Frequency = updateCompetitionRequest.Frequency;
                competition.Organizer = updateCompetitionRequest.Organizer;
                await _footballDbContext.SaveChangesAsync();
                return Ok(competition);
            }


            [HttpDelete]
            [Route("{id:Guid}")]
            public async Task<IActionResult> DeleteCompetition([FromRoute] Guid id)
            {
                var competition = await _footballDbContext.Competitions.FindAsync(id);
                if (competition == null)
                {
                    return NotFound();
                }
                _footballDbContext.Competitions.Remove(competition);
                await _footballDbContext.SaveChangesAsync();
                return Ok(competition);
            }
        }
    }
}








