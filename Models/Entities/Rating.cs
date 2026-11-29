using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace EarbudExplorer.Models
{
    // Represents a single community rating given by a user to an earbud.
    // This is separate from Earbud.Rating, which is the admin "expert" rating.
    public class Rating
    {
        // Primary key for this rating.
        public int RatingId { get; set; }

        // 1-5 star value given by the user.
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Value { get; set; }

        // Foreign key: which earbud was rated.
        public int EarbudId { get; set; }

        // Navigation property for the rated earbud.
        public Earbud Earbud { get; set; } = null!;

        // Foreign key: who rated it. Identity uses string IDs.
        public string UserId { get; set; } = string.Empty;

        // Navigation property for the rating user.
        public IdentityUser User { get; set; } = null!;

        // When the rating was first submitted.
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Set when the user changes their existing rating.
        public DateTime? UpdatedAt { get; set; }
    }
}