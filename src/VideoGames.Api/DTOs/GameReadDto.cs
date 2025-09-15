namespace VideoGames.Api.DTOs
{
    public record GameReadDto(int Id, string Title, string Genre, DateTime? ReleaseDate, int Rating, string Platform);
}
