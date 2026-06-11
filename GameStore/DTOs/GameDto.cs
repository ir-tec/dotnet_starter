using System.ComponentModel.DataAnnotations;

namespace GameStore.DTOs;

public record GameDto(
    int Id,
   [Required][StringLength(50)] string Name,
   [Range(1, 50)] int GenreId,
   [StringLength(50)] string? Genre,
   [Required][Range(0, 1000)] decimal Price,
    DateOnly ReleaseDate
);
public record UpdateVGamesRequest(
    int Id,
   [Required][StringLength(50)] string Name,
   [Range(1, 50)] int GenreId,
   [StringLength(50)] string? Genre,
   [Required][Range(0, 1000)] decimal Price,
    DateOnly ReleaseDate
);
