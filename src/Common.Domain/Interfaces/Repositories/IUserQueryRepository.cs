using Common.Domain.Entities;

namespace Common.Domain.Interfaces.Repositories
{
    public interface IUserQueryRepository
    {
        Task<User> GetUserByName(string name, CancellationToken cancellationToken);
    }
}
