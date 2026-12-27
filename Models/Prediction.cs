namespace Krikbuzz.API.Models
{
    public class Prediction
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public int MatchId { get; set; }

        public Match? Match { get; set; }

        public string PredictedOutcome { get; set; } = string.Empty;

        public int Points { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    }
}
