using Common.Domain.Entities;
using Common.Domain.Interfaces.Repositories;
using Common.Repository.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Repository.ServiceCollection
{
    public static class RepositoryServicesCollection
    {
        public static IServiceCollection AddRepositoryServices(this IServiceCollection services)
        {
            //Configure database connection
            services.AddDbContext<CommonDbContext>(options =>
            {
                options.UseNpgsql("Host=localhost;Database=mydb;Username=myuser;Password=mypassword");
            });

            services.AddScoped<IUserCommandsRepository, UserCommandsRepository>();
            services.AddScoped<IUserQueryRepository, UserQueryRepository>();

            return services;
        }
    }
}
