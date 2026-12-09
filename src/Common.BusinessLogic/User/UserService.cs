using Common.Domain.Dto;
using Common.Domain.Interfaces.BusinessLogic;
using Common.Domain.Interfaces.Repositories;
using UserDomain = Common.Domain.Entities;

namespace Common.BusinessLogic.User
{
    public class UserService(IUserQueryRepository userQueryRepository, IUserCommandsRepository userCommandsRepository) : IUserService
    {
        public Task<UserDomain.User> GetUserByName(string name, CancellationToken cancellationToken)
        {
            return userQueryRepository.GetUserByName(name, cancellationToken);
        }

        public Task SaveUserAsync(UserDto userDto, CancellationToken cancellationToken)
        { 
            var user = UserDomain.User.FromDto(userDto);
            return userCommandsRepository.CreateUserAsync(user, cancellationToken);
        }
    }
}
