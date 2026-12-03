using System.ComponentModel.DataAnnotations;

namespace Beerly.Models
{
    public class BeerStyle
    {
        public int Id { get; set; }

        [Required, MaxLength(60)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string NormalizedName { get; set; } = string.Empty;

        //"Lager", "IPA"...
        [MaxLength(40)]
        public string? Family { get; set; }

        public ModerationStatus Status { get; set; } = ModerationStatus.Unverified;

        public int? CreatedByUserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}