namespace Krikbuzz.API.DTOs
{
    public class CreateBallRequest
    {
        public int MatchId { get; set; }

        public int OverNumber { get; set; }

        public int BallNumber { get; set; }

        public int RunsScored { get; set; }

        public bool IsWicket { get; set; }

        public string Commentary { get; set; } = string.Empty;
    }
}
