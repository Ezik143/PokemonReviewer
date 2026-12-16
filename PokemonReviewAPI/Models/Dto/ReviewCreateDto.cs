using System;
using System.ComponentModel.DataAnnotations;

namespace PokemonReviewAPI.Models.Dto;

public class ReviewCreateDto
{

    [Required]
    [MaxLength(500)]
    public string Text { get; set; } = string.Empty;

    [Range(1, 10)]
    public decimal Rating { get; set; }

    public int PokemonId { get; set; }

    public int ReviewerId { get; set; }
}