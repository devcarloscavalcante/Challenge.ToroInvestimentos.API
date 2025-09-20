using Challenge.ToroInvestimentos.Domain.Entities;

namespace Challenge.ToroInvestimentos.Application.Repositories
{
    public interface IProductRepository
    {
        Task<Product> UpdateAsync(Product product ,CancellationToken cancellationToken);
    }

    public interface IProductReadOnlyRepository 
    {
        Task<IEnumerable<Product?>> GetAllAsync(bool onlyActive, CancellationToken cancellationToken);
    }
}
