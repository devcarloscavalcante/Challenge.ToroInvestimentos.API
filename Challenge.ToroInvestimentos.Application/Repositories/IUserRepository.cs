using Challenge.ToroInvestimentos.Domain.Entities;

namespace Challenge.ToroInvestimentos.Application.Repositories
{
    public interface IUserRepository
    {
    }

    public interface IUserReadOnlyRepository : IUserRepository
    {
        Task<User?> GetByLoginAsync(string login, CancellationToken cancellationToken);
    }
}
