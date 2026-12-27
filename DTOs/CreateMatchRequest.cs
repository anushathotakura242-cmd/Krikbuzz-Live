namespace Krikbuzz.API.DTOs
{
    public class CreateMatchRequest
    {
        public string Team1 { get; set; } = string.Empty;

        public string Team2 { get; set; } = string.Empty;

        public string Status { get; set; } = "Upcoming";

        public int Team1Score { get; set; }

        public int Team1Wickets { get; set; }

        public decimal Overs { get; set; }

        public int? Target { get; set; }
    
}
}
