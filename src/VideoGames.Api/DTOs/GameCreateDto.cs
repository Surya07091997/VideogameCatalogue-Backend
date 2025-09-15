using System.ComponentModel.DataAnnotations;

namespace VideoGames.Api.DTOs
{
    public class GameCreateDto
    {
        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;
        [StringLength(100)]
        public string Genre { get; set; } = string.Empty;
        public DateTime? ReleaseDate { get; set; }
        [Range(0, 100)]
        public int Rating { get; set; }
        [StringLength(100)]
        public string Platform { get; set; } = string.Empty;
    }

    public class GameUpdateDto : GameCreateDto { }
}
