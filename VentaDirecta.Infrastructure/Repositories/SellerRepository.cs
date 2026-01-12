using Microsoft.EntityFrameworkCore;
using VentaDirecta.Application.Interfaces;
using VentaDirecta.Domain.Entities;
using VentaDirecta.Infrastructure.Persistence;

namespace VentaDirecta.Infrastructure.Repositories;

public class SellerRepository : ISellerRepository
{
    private readonly AppDbContext _context;

    public SellerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        return await _context.Sellers
            .IgnoreQueryFilters()
            .AnyAsync(x => x.Email == email);
    }


    public async Task AddAsync(Seller seller)
    {
        await _context.Sellers.AddAsync(seller);
    }

    public async Task<Seller?> GetByIdAsync(Guid id)
    {
        return await _context.Sellers.FindAsync(id);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<(IReadOnlyList<Seller> Items, int TotalCount)>
    SearchAsync(string? search, int skip, int take)
    {
        var query = _context.Sellers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.ToLower();

            query = query.Where(x =>
                x.FullName.ToLower().Contains(search) ||
                x.Email.ToLower().Contains(search));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();

        return (items, totalCount);
    }

 
}
