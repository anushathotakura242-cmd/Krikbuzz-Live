using Krikbuzz.API.DTOs;
using Krikbuzz.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Krikbuzz.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatchesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MatchesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Get all matches
        [HttpGet]
        public async Task<IActionResult> GetMatches()
        {
            var matches = await _context.Matches.ToListAsync();

            return Ok(matches);
        }

        // 2. Get one match by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMatch(int id)
        {
            var match = await _context.Matches.FindAsync(id);

            if (match == null)
            {
                return NotFound("Match not found.");
            }

            return Ok(match);
        }

        // 3. Create a new match
        [HttpPost]
        public async Task<IActionResult> CreateMatch(
            [FromBody] CreateMatchRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Team1) ||
                string.IsNullOrWhiteSpace(request.Team2))
            {
                return BadRequest("Both team names are required.");
            }

            var match = new Match
            {
                Team1 = request.Team1,
                Team2 = request.Team2,
                Status = request.Status,
                Team1Score = request.Team1Score,
                Team1Wickets = request.Team1Wickets,
                Overs = request.Overs,
                Target = request.Target
            };

            _context.Matches.Add(match);

            await _context.SaveChangesAsync();

            return Ok(match);
        }
    }
}
