using Common.Domain.Entities;
using Common.Domain.Interfaces.Repositories;
using Common.Repository.Data;

namespace Common.Repository
{
    public class UserCommandsRepository(CommonDbContext commonDbContext) : IUserCommandsRepository
    {
        public async Task CreateUserAsync(User user, CancellationToken cancellationToken)
        {
            commonDbContext.Users.Add(user);
            await commonDbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
