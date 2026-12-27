
using Krikbuzz.API.Models;
using Krikbuzz.API.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Krikbuzz.API.Services
{
    public class LiveMatchSimulator : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<LiveMatchSimulator> _logger;
        private readonly Random _random = new();

        public LiveMatchSimulator(
            IServiceScopeFactory scopeFactory,
            ILogger<LiveMatchSimulator> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            _logger.LogInformation("Live Match Simulator started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();

                    var context = scope.ServiceProvider
                        .GetRequiredService<ApplicationDbContext>();

                    var hub = scope.ServiceProvider
                        .GetRequiredService<IHubContext<CricketHub>>();

                    // Get demo match
                    var match = await context.Matches
                        .FirstOrDefaultAsync(
                            m => m.Id == 1,
                            stoppingToken);

                    if (match != null && match.Status == "Live")
                    {
                        // Find latest ball
                        var lastBall = await context.Balls
                            .Where(b => b.MatchId == match.Id)
                            .OrderByDescending(b => b.OverNumber)
                            .ThenByDescending(b => b.BallNumber)
                            .ThenByDescending(b => b.Id)
                            .FirstOrDefaultAsync(stoppingToken);

                        int overNumber = 0;
                        int ballNumber = 1;

                        if (lastBall != null)
                        {
                            overNumber = lastBall.OverNumber;
                            ballNumber = lastBall.BallNumber + 1;

                            if (ballNumber > 6)
                            {
                                overNumber++;
                                ballNumber = 1;
                            }
                        }
                        else
                        {
                            int completedOvers =
                                (int)Math.Floor(match.Overs);

                            int existingBalls =
                                completedOvers * 6 +
                                (int)Math.Round(
                                    (match.Overs - completedOvers) * 10);

                            overNumber = existingBalls / 6;
                            ballNumber = existingBalls % 6 + 1;
                        }

                        // Calculate total legal balls
                        int totalBalls =
                            overNumber * 6 + ballNumber;

                        // Stop the match after 20 overs
                        if (totalBalls > 120)
                        {
                            match.Status = "Completed";

                            await context.SaveChangesAsync(
                                stoppingToken);

                            _logger.LogInformation(
                                "Match {MatchId} completed after 20 overs.",
                                match.Id);
                        }
                        else
                        {
                            // Generate cricket outcome
                            int[] possibleRuns = { 0, 1, 2, 3, 4, 6 };

                            int runs = possibleRuns[
                                _random.Next(possibleRuns.Length)];

                            bool isWicket =
                                _random.Next(1, 16) == 1;

                            string commentary;

                            if (isWicket)
                            {
                                runs = 0;
                                commentary =
                                    "Bowled! The batter is out!";
                            }
                            else
                            {
                                commentary = runs switch
                                {
                                    0 => "Dot ball! Good delivery.",
                                    1 => "Quick single taken.",
                                    2 => "Good running between the wickets.",
                                    3 => "Excellent running! Three runs.",
                                    4 => "Beautiful boundary! FOUR!",
                                    6 => "What a massive SIX!",
                                    _ => "The ball is played."
                                };
                            }

                            // Create new ball
                            var ball = new Ball
                            {
                                MatchId = match.Id,
                                OverNumber = overNumber,
                                BallNumber = ballNumber,
                                RunsScored = runs,
                                IsWicket = isWicket,
                                Commentary = commentary
                            };

                            context.Balls.Add(ball);

                            // Update scoreboard
                            match.Team1Score += runs;

                            if (isWicket)
                            {
                                match.Team1Wickets++;
                            }

                            // Update overs
                            match.Overs =
                                Math.Floor(totalBalls / 6m) +
                                (totalBalls % 6) / 10m;

                            // Save database changes
                            await context.SaveChangesAsync(
                                stoppingToken);

                            // Send update to Angular using SignalR
                            var ballUpdate = new
                            {
                                ball.Id,
                                ball.MatchId,
                                ball.OverNumber,
                                ball.BallNumber,
                                ball.RunsScored,
                                ball.IsWicket,
                                ball.Commentary
                            };

                            await hub.Clients.All.SendAsync(
                                "ReceiveBallUpdate",
                                ballUpdate,
                                stoppingToken);

                            _logger.LogInformation(
                                "New ball: {Over}.{Ball} - {Runs} runs",
                                overNumber,
                                ballNumber,
                                runs);
                        }
                    }
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error in Live Match Simulator.");
                }

                await Task.Delay(
                    TimeSpan.FromSeconds(3),
                    stoppingToken);
            }
        }
    }
}
