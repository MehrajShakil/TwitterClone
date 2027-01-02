using TwitterClone.Application.Dtos;
using TwitterClone.Domain.Constants;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Mappings
{
    public static class MappingExtensions
    {
        public static UserDto ToDto(this User user)
        {
            var userRoles = user.UserRoles ?? new List<UserRole>();
            var roles = userRoles.Select(ur => ur.Role.Name).ToList();

            var permissions = roles.Contains(RoleNames.SuperAdmin)
                // The super admin always has every permission, even ones added later.
                ? PermissionNames.All.ToList()
                // Two roles can share a permission, so remove duplicates.
                : userRoles
                    .SelectMany(ur => ur.Role.RolePermissions)
                    .Select(rp => rp.Permission.Name)
                    .Distinct()
                    .ToList();

            return new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                CreatedAt = user.CreatedAt,
                ModifiedAt = user.ModifiedAt,
                Username = user.Username,
                Bio = user.Bio,          
                AvatarUrl = user.AvatarUrl,
                Roles = roles,
                Permissions = permissions
            };
        }

        public static UserDto ToDto(this CreateUserDto user)
        {
            return new UserDto
            {
                Id = Guid.NewGuid(),
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Username = user.Username
            };
        }

        public static TweetDto ToDto(this Tweet tweet)
        {
            return new TweetDto
            {
                Id = tweet.Id,
                UserId = tweet.UserId,
                Content = tweet.Content,
                CreatedAt = tweet.CreatedAt,
                ModifiedAt = tweet.ModifiedAt,
                AuthorName = $"{tweet.User?.FirstName} {tweet.User?.LastName}".Trim(),
                AuthorUsername = tweet.User?.Username ?? string.Empty,
                AuthorAvatarUrl = tweet.User?.AvatarUrl
            };
        }


        public static BookmarkDto ToDto(this Bookmark bookmark)
        {
            return new BookmarkDto
            {
                Id = bookmark.Id,
                UserId = bookmark.UserId,
                TweetId = bookmark.TweetId,
                CreatedAt = bookmark.CreatedAt
            };
        }

        public static LikeDto ToDto(this Like like)
        {
            return new LikeDto
            {
                Id = like.Id,
                UserId = like.UserId,
                TweetId = like.TweetId,
                CreatedAt = like.CreatedAt
            };
        }

        public static FollowDto ToDto(this Follow follow)
        {
            return new FollowDto
            {
                Id = follow.Id,
                FollowerId = follow.FollowerId,
                FollowingId = follow.FollowingId,
                CreatedAt = follow.CreatedAt
            };
        }

        public static RetweetDto ToDto(this Retweet retweet)
        {
            return new RetweetDto
            {
                Id = retweet.Id,
                UserId = retweet.UserId,
                TweetId = retweet.TweetId,
                Comment = retweet.Comment,
                CreatedAt = retweet.CreatedAt,
                ModifiedAt = retweet.ModifiedAt
            };
        }

        public static MessageDto ToDto(this Message message)
        {
            return new MessageDto
            {
                Id = message.Id,
                SenderId = message.SenderId,
                ReceiverId = message.ReceiverId,
                Content = message.Content,
                SentAt = message.SentAt,
                IsRead = message.IsRead,
                ModifiedAt = message.ModifiedAt
            };
        }

        public static NotificationDto ToDto(this Notification notification)
        {
            return new NotificationDto
            {
                Id = notification.Id,
                Type = notification.Type,
                Message = notification.GetMessage(),
                ActorName = $"{notification.TriggeredByUser?.FirstName} {notification.TriggeredByUser?.LastName}".Trim(),
                ActorUsername = notification.TriggeredByUser?.Username ?? string.Empty,
                ActorAvatarUrl = notification.TriggeredByUser?.AvatarUrl,
                TweetId = notification.TweetId,
                CommentId = notification.CommentId,
                Preview = notification.Comment?.Content ?? notification.Tweet?.Content,
                IsRead = notification.IsRead,
                CreatedAt = notification.CreatedAt
            };
        }

        public static UserSummaryDto ToSummaryDto(this User user)
        {
            return new UserSummaryDto
            {
                Id = user.Id,
                Name = $"{user.FirstName} {user.LastName}".Trim(),
                Username = user.Username,
                AvatarUrl = user.AvatarUrl
            };
        }

        public static RoleDto ToDto(this Role role)
        {
            return new RoleDto
            {
                Id = role.Id,
                Name = role.Name,
                Permissions = role.Name == RoleNames.SuperAdmin
                    ? PermissionNames.All.ToList()
                    : role.RolePermissions.Select(rp => rp.Permission.Name).ToList(),
                Assignable = role.Name != RoleNames.SuperAdmin,
            };
        }

        public static CommentDto ToDto(this Comment comment)
        {
            return new CommentDto
            {
                Id = comment.Id,
                TweetId = comment.TweetId,
                UserId = comment.UserId,
                AuthorName = $"{comment.User?.FirstName} {comment.User?.LastName}".Trim(),
                AuthorUsername = comment.User?.Username ?? string.Empty,
                AuthorAvatarUrl = comment.User?.AvatarUrl,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt
            };
        }



    }
}
