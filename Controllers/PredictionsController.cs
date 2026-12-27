using Krikbuzz.API.DTOs;
using Krikbuzz.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Krikbuzz.API.Controllers
{
        [ApiController]
        [Route("api/[controller]")]
        public class PredictionsController : ControllerBase
        {
            private readonly ApplicationDbContext _context;

            public PredictionsController(ApplicationDbContext context)
            {
                _context = context;
            }

            // POST: api/Predictions
            [HttpPost]
            public async Task<IActionResult> CreatePrediction(
                [FromBody] CreatePredictionRequest request)
            {
                var match = await _context.Matches.FindAsync(request.MatchId);

                if (match == null)
                {
                    return NotFound("Match not found.");
                }

                var user = await _context.Users.FindAsync(request.UserId);

                if (user == null)
                {
                    return NotFound("User not found.");
                }

                var prediction = new Prediction
                {
                    MatchId = request.MatchId,
                    UserId = request.UserId,
                    PredictedOutcome = request.PredictedOutcome,
                    Points = 0,
                    SubmittedAt = DateTime.UtcNow
                };

                _context.Predictions.Add(prediction);

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Message = "Prediction submitted successfully!",
                    prediction.Id,
                    prediction.MatchId,
                    prediction.UserId,
                    prediction.PredictedOutcome,
                    prediction.Points,
                    prediction.SubmittedAt
                });
            }

            // GET: api/Predictions/match/1
            [HttpGet("match/{matchId}")]
            public async Task<IActionResult> GetPredictions(int matchId)
            {
                var predictions = await _context.Predictions
                    .Where(p => p.MatchId == matchId)
                    .Select(p => new
                    {
                        p.Id,
                        p.MatchId,
                        p.UserId,
                        p.PredictedOutcome,
                        p.Points,
                        p.SubmittedAt
                    })
                    .ToListAsync();

                return Ok(predictions);
            }
        }
}

