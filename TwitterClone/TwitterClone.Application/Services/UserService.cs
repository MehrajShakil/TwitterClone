using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Mappings;
using TwitterClone.Domain.Constants;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITweetRepository _tweetRepository;
        private readonly ITweetService _tweetService;
        private readonly ILikeRepository _likeRepository;
        private readonly IBookmarkRepository _bookmarkRepository;
        private readonly IRetweetRepository _retweetRepository;
        private readonly IFollowRepository _followRepository;
        private readonly IMessageRepository _messageRepository;
        private readonly INotificationRepository _notificationRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IRoleRepository _roleRepository;

        public UserService(
            IUserRepository userRepository,
            ITweetRepository tweetRepository,
            ITweetService tweetService,
            ILikeRepository likeRepository,
            IBookmarkRepository bookmarkRepository,
            IRetweetRepository retweetRepository,
            IFollowRepository followRepository,
            IMessageRepository messageRepository,
            INotificationRepository notificationRepository,
            IPasswordHasher passwordHasher,
            IRoleRepository roleRepository)
        {
            _userRepository = userRepository;
            _tweetRepository = tweetRepository;
            _tweetService = tweetService;
            _likeRepository = likeRepository;
            _bookmarkRepository = bookmarkRepository;
            _retweetRepository = retweetRepository;
            _followRepository = followRepository;
            _messageRepository = messageRepository;
            _notificationRepository = notificationRepository;
            _passwordHasher = passwordHasher;
            _roleRepository = roleRepository;
        }

        public UserDto? CreateUser(CreateUserDto createUserDto)
        {
            if (string.IsNullOrWhiteSpace(createUserDto.FirstName) ||
               string.IsNullOrWhiteSpace(createUserDto.LastName) ||
               string.IsNullOrWhiteSpace(createUserDto.Email))
            {
                return null;
            }

            var existingUser = _userRepository.GetUserByEmail(createUserDto.Email);

            if (existingUser != null)
            {
                return null;
            }

            var user = new User()
            {
                FirstName = createUserDto.FirstName.Trim(),
                LastName = createUserDto.LastName.Trim(),
                Email = createUserDto.Email.Trim(),
                Username = createUserDto.Username.Trim(),
                PasswordHash = _passwordHasher.Hash(createUserDto.ToDto(), createUserDto.Password),
            };

            var userRole = _roleRepository.GetRoleByName(RoleNames.User)
                    ?? throw new InvalidOperationException($"The '{RoleNames.User}' role is missing. Did you run the migration?");

            user.UserRoles.Add(new UserRole(Guid.NewGuid()) { Role = userRole });

            var createdUser = _userRepository.AddUser(user);

            return createdUser.ToDto();
        }

        public bool DeleteUser(Guid id)
        {
            var user = _userRepository.GetUserById(id);

            if (user == null)
            {
                return false;
            }

            // A user's tweets can't outlive the user. Going through the tweet service
            // also removes the likes, bookmarks and retweets other users left on them.
            foreach (var tweet in _tweetRepository.GetTweetsByUserId(id))
            {
                _tweetService.DeleteTweet(id, tweet.Id);
            }

            // Neither can the user's own activity and relationships.
            _likeRepository.DeleteLikesByUserId(id);
            _bookmarkRepository.DeleteBookmarksByUserId(id);
            _retweetRepository.DeleteRetweetsByUserId(id);
            _followRepository.DeleteFollowsByUserId(id);
            _messageRepository.DeleteMessagesByUserId(id);
            _notificationRepository.DeleteNotificationsByUserId(id);

            return _userRepository.DeleteUser(user);
        }

        public UserDto? GetUserById(Guid id)
        {
            var user = _userRepository.GetUserById(id);

            return user?.ToDto();
        }

        public List<UserDto> GetUsers()
        {
            return _userRepository.GetUsers()
                .OrderBy(u => u.CreatedAt)
                .Select(u => u.ToDto())
                .ToList();
        }

        // For the @mention suggestions.
        public List<UserSummaryDto> SearchUsers(Guid currentUserId, string? query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return [];
            }

            return _userRepository.SearchUsers(query.Trim(), currentUserId, take: 5)
                .Select(u => u.ToSummaryDto())
                .ToList();
        }

        public bool IsUsernameTaken(string username, Guid? exceptUserId = null)
        {
            return _userRepository.GetUsersByUsernames([username.Trim()]).Any(u => u.Id != exceptUserId);
        }

        public UserDto? UpdateUser(Guid id, UpdateUserDto updateUserDto)
        {
            var user = _userRepository.GetUserById(id);

            if (user == null)
            {
                return null;
            }

            user.FirstName = updateUserDto.FirstName.Trim();
            user.LastName = updateUserDto.LastName.Trim();
            user.Username = updateUserDto.Username.Trim();
            user.Bio = updateUserDto.Bio.Trim();
            user.AvatarUrl = updateUserDto.AvatarUrl?.Trim();
            user.MarkAsModified();

            _userRepository.UpdateUser(user);

            return user.ToDto();
        }

        public UserDto? UpdateUserPhoneNumber(Guid id, string phoneNumber)
        {
            var user = _userRepository.GetUserById(id);

            if (user == null)
            {
                return null;
            }

            user.PhoneNumber = phoneNumber.Trim();
            user.MarkAsModified();

            _userRepository.UpdateUser(user);

            return user.ToDto();
        }

        public SetRolesResult SetRoles(Guid actorId, bool actorIsSuperAdmin, Guid userId, List<string> roleNames)
        {
            // Rule 1
            if (actorId == userId)
            {
                return SetRolesResult.NotAllowed("You can't change your own roles.");
            }

            var user = _userRepository.GetUserById(userId);
            if (user is null)
            {
                return SetRolesResult.NotFound();
            }

            var current = user.UserRoles.Select(ur => ur.Role.Name).ToHashSet();

            // Rule 2
            if (current.Contains(RoleNames.SuperAdmin))
            {
                return SetRolesResult.NotAllowed("The super admin's roles are set in configuration.");
            }

            // Rule 4: editing an admin
            if (current.Contains(RoleNames.Admin) && !actorIsSuperAdmin)
            {
                return SetRolesResult.NotAllowed("Only the super admin can change an admin's roles.");
            }

            // Match names case-insensitively, then use the stored spelling.
            var rolesByName = _roleRepository.GetRoles().ToDictionary(r => r.Name, StringComparer.OrdinalIgnoreCase);

            var requested = roleNames
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name.Trim())
                .Append(RoleNames.User) // Rule 5
                .ToList();

            var unknown = requested.FirstOrDefault(name => !rolesByName.ContainsKey(name));
            if (unknown is not null)
            {
                return SetRolesResult.Invalid($"Unknown role '{unknown}'.");
            }

            var wanted = requested.Select(name => rolesByName[name].Name).ToHashSet();

            // Rule 3
            if (wanted.Contains(RoleNames.SuperAdmin))
            {
                return SetRolesResult.NotAllowed("The SuperAdmin role is set in configuration only.");
            }

            // Rule 4: granting Admin
            if (wanted.Contains(RoleNames.Admin) && !actorIsSuperAdmin)
            {
                return SetRolesResult.NotAllowed("Only the super admin can grant the Admin role.");
            }

            foreach (var userRole in user.UserRoles.Where(ur => !wanted.Contains(ur.Role.Name)).ToList())
            {
                _userRepository.RemoveUserRole(userRole);
            }

            foreach (var name in wanted.Where(name => !current.Contains(name)))
            {
                _userRepository.AddUserRole(new UserRole(Guid.NewGuid()) { UserId = user.Id, RoleId = rolesByName[name].Id });
            }

            // Reload, so the DTO has every role and permission name.
            return SetRolesResult.Ok(_userRepository.GetUserById(userId)!.ToDto());
        }
    }
}
