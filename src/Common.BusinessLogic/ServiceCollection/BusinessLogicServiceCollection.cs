using Common.BusinessLogic.User;
using Common.Domain.Interfaces.BusinessLogic;
using Microsoft.Extensions.DependencyInjection;

namespace Common.BusinessLogic.ServiceCollection
{
    public static class BusinessLogicServiceCollection
    {
        public static IServiceCollection AddBusinessLogicServices(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            return services;
        }
    }
}
