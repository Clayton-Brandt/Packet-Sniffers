using System.ComponentModel.DataAnnotations;

namespace EarbudExplorer.Models
{
    // Request body used when a user submits a rating.
    public class RatingRequest
    {
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Value { get; set; }
    }
}