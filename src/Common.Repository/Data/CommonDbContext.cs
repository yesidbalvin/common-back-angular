using Common.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Common.Repository.Data
{
    public class CommonDbContext(DbContextOptions<CommonDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
    }
}
