using System.ComponentModel.DataAnnotations;

namespace Beerly.Models
{
    public class Brewery
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        // Lower-case, accent-free form of the name, used to catch duplicates
        [Required, MaxLength(150)]
        public string NormalizedName { get; set; } = string.Empty;

        // Two-letter ISO country code
        [Required, StringLength(2, MinimumLength = 2)]
        public string Country { get; set; } = string.Empty;

        public ModerationStatus Status { get; set; } = ModerationStatus.Unverified;

       
        [MaxLength(30)]
        public string? Source { get; set; }

        public int? CreatedByUserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}