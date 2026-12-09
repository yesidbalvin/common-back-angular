using Common.Domain.Entities;

namespace Common.Domain.Interfaces.Repositories
{
    public interface IUserCommandsRepository
    {
        Task CreateUserAsync(User user, CancellationToken cancellationToken);
    }
}
