namespace PokemonReviewAPI.Models.Entities;

public class Review
{
    //psychopath 
    private decimal _rating; //field 
    public int Id { get; set; }
    public decimal Rating
    {
        get { return _rating; }
        set
        {
            if (value > 10)
            {
                throw new ArgumentOutOfRangeException("limit is 10");
            }
            _rating = value;
        }
    }
    public string Title { get; set; } = string.Empty;
    public int ReviewerId { get; set; }
    public Reviewer Reviewer { get; set; } = null!;
    public int PokemonId { get; set; }
    public Pokemon Pokemon { get; set; } = null!;
}
