using Common.Domain.Dto;
using Common.Domain.Interfaces.BusinessLogic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Common.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController(IUserService userService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create(UserDto userDto, CancellationToken cancellationToken)
        {
            if(userDto is null)
            {
                return BadRequest();
            }

            await userService.SaveUserAsync(userDto, cancellationToken);

            return Ok(userDto);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetByName(string name, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest();
            }
            var user = await userService.GetUserByName(name, cancellationToken);
            if (user is null)
            {
                return NotFound();
            }
            return Ok(user);
        }
    }
}
