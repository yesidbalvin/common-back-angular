using Common.Domain.Interfaces.BusinessLogic;

namespace Common.ConsoleApp
{
    public class UserApp(IUserService userService)
    {
        public async Task RunAsync(CancellationToken cancellationToken)
        {
            var userName = "John Doe";
            var user = await userService.GetUserByName(userName, cancellationToken);
            if(user != null)
            {
                Console.WriteLine($"User found: {user.Name}");
            }
            else
            {
                Console.WriteLine($"User not found: {userName}");
            }
        }
    }
}
