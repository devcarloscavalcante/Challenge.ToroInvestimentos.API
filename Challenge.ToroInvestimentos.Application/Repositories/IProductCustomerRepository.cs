using Challenge.ToroInvestimentos.Domain.Entities;

namespace Challenge.ToroInvestimentos.Application.Repositories
{
    public interface IProductCustomerRepository 
    {
        Task<ProductCustomer> CreateAsync(ProductCustomer productCustomer, CancellationToken cancellationToken);
        Task<ProductCustomer> UpdateAsync(ProductCustomer productCustomer, CancellationToken cancellationToken);
    }

    public interface IProductCustomerReadOnlyRepository
    {
        Task<IEnumerable<ProductCustomer?>> GetProductsByCustomerAsync(long customerId, CancellationToken cancellationToken);
    }
}
