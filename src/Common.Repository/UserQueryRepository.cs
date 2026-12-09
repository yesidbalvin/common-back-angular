using Common.Domain.Entities;
using Common.Domain.Interfaces.Repositories;
using Common.Repository.Data;
using Microsoft.EntityFrameworkCore;

namespace Common.Repository
{
    public class UserQueryRepository : IUserQueryRepository
    {
        private readonly CommonDbContext _context;

        public UserQueryRepository(CommonDbContext context) => _context = context;

        public async Task<User> GetUserByName(string name, CancellationToken cancellationToken) => await _context.Users.Where(u => u.Name == name).SingleOrDefaultAsync(cancellationToken);
    }
}
