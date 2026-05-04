using System.ComponentModel.DataAnnotations;

namespace TopMovies.Models;

/// <summary>
/// Represents a movie stored in the SQL Server database.
/// </summary>
public class Movie
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    [Display(Name = "Назва")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    [Display(Name = "Режисер")]
    public string Director { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Display(Name = "Жанр")]
    public string Genre { get; set; } = string.Empty;

    [Required]
    [Range(1888, 2100)]
    [Display(Name = "Рік випуску")]
    public int Year { get; set; }

    /// <summary>
    /// Relative path under wwwroot/images/posters/ or full URL.
    /// </summary>
    [MaxLength(500)]
    [Display(Name = "Постер")]
    public string? PosterPath { get; set; }

    [Required]
    [MaxLength(1000)]
    [Display(Name = "Короткий опис")]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Personal ranking position (1–10).
    /// </summary>
    [Range(1, 10)]
    [Display(Name = "Позиція")]
    public int Rank { get; set; }

    /// <summary>
    /// IMDb-style rating stored for display purposes.
    /// </summary>
    [Range(0.0, 10.0)]
    [Display(Name = "Рейтинг")]
    public double Rating { get; set; }

    /// <summary>
    /// YouTube trailer URL (full URL, e.g. https://www.youtube.com/watch?v=XXXXX).
    /// The view converts it to an embed URL automatically.
    /// </summary>
    [MaxLength(500)]
    [Display(Name = "Трейлер (YouTube)")]
    public string? TrailerUrl { get; set; }
}
