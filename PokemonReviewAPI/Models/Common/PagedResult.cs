namespace PokemonReviewAPI.Models.Common
{
    public class PagedResult<T>
    {
        public ICollection<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
    }
}