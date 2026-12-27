namespace Krikbuzz.API.Models
{
    public class Match
    {
        public int Id { get; set; }

        public string Team1 { get; set; } = string.Empty;

        public string Team2 { get; set; } = string.Empty;

        public string Status { get; set; } = "Upcoming";

        public int Team1Score { get; set; }

        public int Team1Wickets { get; set; }

        public decimal Overs { get; set; }

        public int? Target { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Ball> Balls { get; set; } = new List<Ball>();

        public ICollection<Prediction> Predictions { get; set; } = new List<Prediction>();
    }
}
