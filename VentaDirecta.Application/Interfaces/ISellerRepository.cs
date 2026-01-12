using VentaDirecta.Domain.Entities;

namespace VentaDirecta.Application.Interfaces;

public interface ISellerRepository
{
    Task<bool> ExistsByEmailAsync(string email);
    Task AddAsync(Seller seller);
    Task<Seller?> GetByIdAsync(Guid id);
    Task SaveChangesAsync();

    Task<(IReadOnlyList<Seller> Items, int TotalCount)>
    SearchAsync(string? search, int skip, int take);

}
