using System.ComponentModel.DataAnnotations;

namespace Krikbuzz.API.DTOs
{
    public class CreatePredictionRequest
    {
        [Required]
        public int MatchId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string PredictedOutcome { get; set; } = string.Empty;
    }
}

