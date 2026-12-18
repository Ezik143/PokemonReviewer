using Microsoft.EntityFrameworkCore;
using PokemonReviewAPI.Data;
using PokemonReviewAPI.interfaces;
using PokemonReviewAPI.Models.Common;
using PokemonReviewAPI.Models.Entities;

namespace PokemonReviewAPI.repository;

public class ReviewerRepository : IReviewerRepository
{
    private readonly ApplicationDbContext _context;
    public ReviewerRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public bool CreateReviewer(Reviewer review)
    {
        _context.Add(review);
        return Save();
    }

    public bool UpdateReviewer(Reviewer reviewer)
    {
        _context.Update(reviewer);
        return Save();
    }

    public bool DeleteReviewer(Reviewer reviewer)
    {
        _context.Remove(reviewer);
        return Save();
    }
    public Reviewer GetReviewerbyId(int reviewerId)
    {
        return _context.Reviewers.FirstOrDefault(r => r.Id == reviewerId);
    }

    public ICollection<Review> GetReviews()
    {
        return _context.Reviews.ToList();
    }

    public ICollection<Review> GetReviewsByReviewer(int reviewerId)
    {
        var reviews = _context.Reviews.Where(r => r.ReviewerId == reviewerId).ToList();
        return reviews;
    }

    public bool ReviewerExist(int reviewerId)
    {
        return _context.Reviewers.Any(r => r.Id == reviewerId);
    }

    public bool Save()
    {
        var save = _context.SaveChanges();

        return save > 0 ? true : false;
    }

    public PagedResult<Reviewer> GetPage(int page = 1, int pageSize = 10)
    {
        var query = _context.Reviewers
                    .AsNoTracking()
                    .OrderBy(i => i.Id);

        return new PagedResult<Reviewer>
        {
            Items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
            TotalCount = query.Count(),
        };
    }

    public ICollection<Reviewer> GetReviewer()
    {
        var query = _context.Reviewers.ToList();
        return query;
    }

    public async Task<Reviewer> GetReviewById(int id)
    {
        var query = await _context.Reviewers.FindAsync(id);
        if (query == null)
        {
            throw new Exception("Id not found");
        }
        return query;
    }
}
