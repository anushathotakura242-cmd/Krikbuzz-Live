namespace Krikbuzz.API.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public int MatchId { get; set; }

        public string Message { get; set; } = string.Empty;

        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}
