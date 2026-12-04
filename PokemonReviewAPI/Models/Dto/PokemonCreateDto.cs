using System.ComponentModel.DataAnnotations;

namespace PokemonReviewAPI.Models.Dto;

public class PokemonCreateDto
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public string Picture { get; set; } = string.Empty;
}