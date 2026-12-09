using Common.Domain.Dto;
using UserDomain = Common.Domain.Entities;

namespace Common.Domain.Interfaces.BusinessLogic
{
    public interface IUserService
    {
        public Task<UserDomain.User> GetUserByName(string name, CancellationToken cancellationToken);
        Task SaveUserAsync(UserDto userDto, CancellationToken cancellationToken);
    }
}
