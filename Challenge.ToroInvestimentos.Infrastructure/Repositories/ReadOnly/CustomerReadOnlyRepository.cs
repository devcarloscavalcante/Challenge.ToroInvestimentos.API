using Challenge.ToroInvestimentos.Application.Repositories;
using Challenge.ToroInvestimentos.Domain.Entities;
using Challenge.ToroInvestimentos.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Challenge.ToroInvestimentos.Infrastructure.Repositories
{
    public class CustomerReadOnlyRepository : ICustomerReadOnlyRepository
    {
        private readonly IDbContext _dbContext;
        private readonly ILogger<CustomerReadOnlyRepository> _logger;
        public Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
