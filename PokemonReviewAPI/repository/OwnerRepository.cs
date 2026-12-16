using System;
using Microsoft.EntityFrameworkCore;
using PokemonReviewAPI.Data;
using PokemonReviewAPI.interfaces;
using PokemonReviewAPI.Models.Common;
using PokemonReviewAPI.Models.Entities;

namespace PokemonReviewAPI.repository;

public class OwnerRepository : IOwnerRepository
{
    private readonly ApplicationDbContext _context;
    public OwnerRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public bool CreateOwner(Owner owner)
    {
        _context.Add(owner);
        return Save();
    }

    public bool UpdateOwner(Owner owner)
    {
        _context.Update(owner);
        return Save();
    }

    public bool DeleteOwner(Owner owner)
    {
        _context.Remove(owner);
        return Save();
    }

    public Owner GetOwnerById(int ownerId)
    {
        var owner = _context.Owners.FirstOrDefault(o => o.Id == ownerId);
        if (owner == null)
        {
            throw new Exception("not found");
        }
        return owner;
    }

    public ICollection<Owner> GetOwners()
    {
        return _context.Owners.ToList();
    }

    public ICollection<Owner> GetOwnersofPokemon(int pokeId)
    {
        var owners = _context.Owners.Where(o => o.PokemonOwners.Any(po => po.PokemonId == pokeId)).ToList();
        return owners;
    }

    public ICollection<Pokemon> GetPokemonByOwner(int ownerId)
    {
        var pokemons = _context.Pokemons.Where(p => p.PokemonOwners.Any(po => po.OwnerId == ownerId)).ToList();
        return pokemons;
    }

    public bool OwnerExist(int ownerId)
    {
        return _context.Owners.Any(o => o.Id == ownerId);
    }
    public bool Save()
    {
        var saved = _context.SaveChanges();
        return saved > 0 ? true : false;
    }

    public PagedResult<Owner> GetPage(int page = 1, int pageSize = 10)
    {
        var query = _context.Owners
        .AsNoTracking()
        .OrderBy(o => o.Id);

        return new PagedResult<Owner>
        {
            Items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
            TotalCount = query.Count()
        };
    }
}
