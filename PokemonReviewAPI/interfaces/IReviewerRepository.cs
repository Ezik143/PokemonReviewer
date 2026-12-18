using PokemonReviewAPI.Models.Common;
using PokemonReviewAPI.Models.Entities;

namespace PokemonReviewAPI.interfaces;

public interface IReviewerRepository
{
    PagedResult<Reviewer> GetPage(int page = 1, int pageSize = 10);
    ICollection<Reviewer> GetReviewer();
    Task<Reviewer> GetReviewById(int id);
    ICollection<Review> GetReviews();
    ICollection<Review> GetReviewsByReviewer(int reviewerId);
    bool ReviewerExist(int reviewerId);
    bool CreateReviewer(Reviewer review);
    bool UpdateReviewer(Reviewer reviewer);
    bool DeleteReviewer(Reviewer reviewer);
    bool Save();
}
