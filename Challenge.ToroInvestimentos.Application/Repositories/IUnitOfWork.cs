using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Challenge.ToroInvestimentos.Application.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        ICustomerReadOnlyRepository CustomerReadOnlyRepository { get; }
        IProductCustomerEventReadOnlyRepository ProductCustomerEventReadOnlyRepository { get; }
        IProductCustomerReadOnlyRepository ProductCustomerReadOnlyRepository { get; }
        IProductReadOnlyRepository ProductReadOnlyRepository { get; }
        IUserReadOnlyRepository UserReadOnlyRepository { get; }

        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
        Task<int> SaveChangesAsync();
    }
}
