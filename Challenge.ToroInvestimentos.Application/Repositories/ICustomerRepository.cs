using Challenge.ToroInvestimentos.Domain.Entities;

namespace Challenge.ToroInvestimentos.Application.Repositories
{
    public interface ICustomerRepository 
    {
        Task<Customer?> UpdateAsync(Customer entity, CancellationToken cancellationToken);
    }
    public interface ICustomerReadOnlyRepository
    {
        Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    }
}
