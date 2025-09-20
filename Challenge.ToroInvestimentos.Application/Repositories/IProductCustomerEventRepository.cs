using Challenge.ToroInvestimentos.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Challenge.ToroInvestimentos.Application.Repositories
{
    public interface IProductCustomerEventRepository
    {
        Task<ProductCustomer> AddAsync(ProductCustomer entity, CancellationToken cancellationToken);
        Task<ProductCustomer> UpdateAsync(ProductCustomer entity, CancellationToken cancellationToken);
    }

    public interface IProductCustomerEventReadOnlyRepository 
    {
        Task<ProductCustomer?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    }
}
