
using Krikbuzz.API.DTOs;
using Krikbuzz.API.Models;
using Krikbuzz.API.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Krikbuzz.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BallsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<CricketHub> _hubContext;

        public BallsController(
            ApplicationDbContext context,
            IHubContext<CricketHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        // POST: api/Balls
        [HttpPost]
        public async Task<IActionResult> AddBall(
            [FromBody] CreateBallRequest request)
        {
            var match = await _context.Matches.FindAsync(request.MatchId);

            if (match == null)
            {
                return NotFound("Match not found.");
            }

            var ball = new Ball
            {
                MatchId = request.MatchId,
                OverNumber = request.OverNumber,
                BallNumber = request.BallNumber,
                RunsScored = request.RunsScored,
                IsWicket = request.IsWicket,
                Commentary = request.Commentary,
                CreatedAt = DateTime.UtcNow
            };

            _context.Balls.Add(ball);

            await _context.SaveChangesAsync();

            var ballUpdate = new
            {
                ball.Id,
                ball.MatchId,
                ball.OverNumber,
                ball.BallNumber,
                ball.RunsScored,
                ball.IsWicket,
                ball.Commentary,
                ball.CreatedAt
            };

            // Send live update to connected users
            await _hubContext.Clients.All.SendAsync(
                "ReceiveBallUpdate",
                ballUpdate
            );

            return Ok(new
            {
                Message = "Ball added and live update sent successfully!",
                Ball = ballUpdate
            });
        }

        // GET: api/Balls/match/1
        [HttpGet("match/{matchId}")]
        public async Task<IActionResult> GetBalls(int matchId)
        {
            var match = await _context.Matches.FindAsync(matchId);

            if (match == null)
            {
                return NotFound("Match not found.");
            }

            var balls = await _context.Balls
                .Where(b => b.MatchId == matchId)
                .OrderBy(b => b.OverNumber)
                .ThenBy(b => b.BallNumber)
                .Select(b => new
                {
                    b.Id,
                    b.MatchId,
                    b.OverNumber,
                    b.BallNumber,
                    b.RunsScored,
                    b.IsWicket,
                    b.Commentary,
                    b.CreatedAt
                })
                .ToListAsync();

            return Ok(balls);
        }
    }
}
