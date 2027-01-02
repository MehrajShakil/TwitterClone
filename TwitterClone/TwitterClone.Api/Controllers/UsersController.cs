using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using TwitterClone.Api.Attributes;
using TwitterClone.Api.Extensions;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Constants;

namespace TwitterClone.Api.Controllers
{

    // api/users
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {

        private readonly IUserService _userService;

        public UsersController(
            IUserService userService)
        {
            _userService = userService;
        }


        // GET /api/users
        [HttpGet]
        [ProducesResponseType(typeof(List<UserDto>), StatusCodes.Status200OK)]
        public IActionResult GetUsers()
        {
            return Ok(_userService.GetUsers());
        }

        // GET /api/users/search?q={start of a username or name}
        [HttpGet("search")]
        [ProducesResponseType(typeof(List<UserSummaryDto>), StatusCodes.Status200OK)]
        public IActionResult SearchUsers([FromQuery] string? q)
        {
            return Ok(_userService.SearchUsers(User.GetUserId(), q));
        }

        // POST /api/users
        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult CreateUser([FromBody] CreateUserDto createUserDto)
        {
            if (_userService.IsUsernameTaken(createUserDto.Username))
            {
                return UsernameTaken();
            }

            var createdUser = _userService.CreateUser(createUserDto);

            if (createdUser is null)
            {
                // Input is already validated by [ApiController], so the only failure left is a taken email.
                return Conflict($"A user with email '{createUserDto.Email}' already exists.");
            }

            return CreatedAtAction(nameof(GetUserById), new { id = createdUser.Id }, createdUser);
        }


        // GET /api/users/{id}
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetUserById([FromRoute] Guid id)
        {
            var user = _userService.GetUserById(id);

            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        // GET /api/users/me
        [HttpGet("me")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetMe()
        {
            var user = _userService.GetUserById(User.GetUserId());
            return user is null ? NotFound() : Ok(user);
        }

        // PUT /api/users/me
        [HttpPut("me")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult UpdateMe([FromBody] UpdateUserDto updateUserDto)
        {
            if (_userService.IsUsernameTaken(updateUserDto.Username, User.GetUserId()))
            {
                return UsernameTaken();
            }

            var user = _userService.UpdateUser(User.GetUserId(), updateUserDto);
            return user is null ? NotFound() : Ok(user);
        }

        // PUT /api/users/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult UpdateUser([FromRoute] Guid id, [FromBody] UpdateUserDto updateUserDto)
        {
            if (_userService.IsUsernameTaken(updateUserDto.Username, id))
            {
                return UsernameTaken();
            }

            var user = _userService.UpdateUser(id, updateUserDto);

            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }


        // PATCH /api/users/{id}/phoneNumber
        [HttpPatch("{id}/phoneNumber")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UpdateUserPhoneNumber([FromRoute] Guid id, [FromBody, Required, Phone] string phoneNumber)
        {
            var user = _userService.UpdateUserPhoneNumber(id, phoneNumber);

            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        // DELETE /api/users/{id}
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteUser([FromRoute] Guid id)
        {
            var isDeleted = _userService.DeleteUser(id);

            if (isDeleted == false)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT /api/users/{id}/roles   body: { "roles": ["Moderator"] }
        [HttpPut("{id}/roles")]
        [HasPermission(PermissionNames.RolesManage)]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult SetRoles([FromRoute] Guid id, [FromBody] SetUserRolesDto setUserRolesDto)
        {
            var result = _userService.SetRoles(
                User.GetUserId(),
                User.IsInRole(RoleNames.SuperAdmin),
                id,
                setUserRolesDto.Roles);

            return result.Status switch
            {
                SetRolesStatus.Ok => Ok(result.User),
                SetRolesStatus.NotFound => NotFound(),
                SetRolesStatus.InvalidRole => BadRequest(new { field = "roles", message = result.Error }),
                _ => StatusCode(StatusCodes.Status403Forbidden, new { field = "roles", message = result.Error }),
            };
        }

        private ConflictObjectResult UsernameTaken()
        {
            return Conflict(new { field = "username", message = "That username is already taken." });
        }

    }
}
