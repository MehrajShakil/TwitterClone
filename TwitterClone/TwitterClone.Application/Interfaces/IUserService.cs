using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces
{
    public interface IUserService
    {
        UserDto? CreateUser(CreateUserDto createUserDto);
        UserDto? GetUserById(Guid id);
        UserDto? UpdateUser(Guid id, UpdateUserDto updateUserDto);
        UserDto? UpdateUserPhoneNumber(Guid id, string phoneNumber);
        bool DeleteUser(Guid id);
        List<UserDto> GetUsers();
        List<UserSummaryDto> SearchUsers(Guid currentUserId, string? query);
        bool IsUsernameTaken(string username, Guid? exceptUserId = null);
        SetRolesResult SetRoles(Guid actorId, bool actorIsSuperAdmin, Guid userId, List<string> roleNames);
    }
}
