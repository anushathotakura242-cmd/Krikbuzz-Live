namespace Krikbuzz.API.Models
{
    public class Ball
    {
        public int Id { get; set; }

        public int MatchId { get; set; }

        public Match? Match { get; set; }

        public int OverNumber { get; set; }

        public int BallNumber { get; set; }

        public int RunsScored { get; set; }

        public bool IsWicket { get; set; }

        public string Commentary { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
