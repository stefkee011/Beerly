using System.ComponentModel.DataAnnotations;

namespace Beerly.Models
{
    public class CreateBreweryRequest
    {
        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required, CountryCode]
        public string Country { get; set; } = string.Empty;

        public bool ConfirmNew { get; set; }
    }

    public class CreateStyleRequest
    {
        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        public bool ConfirmNew { get; set; }
    }
}