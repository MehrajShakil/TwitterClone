using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Mappings;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Services
{
    public class NotificationService : INotificationService
    {
        private const int PageSize = 20;

        private readonly INotificationRepository _notificationRepository;
        private readonly IUserRepository _userRepository;

        public NotificationService(
            INotificationRepository notificationRepository,
            IUserRepository userRepository)
        {
            _notificationRepository = notificationRepository;
            _userRepository = userRepository;
        }

        public void NotifyLike(Guid likedByUserId, Guid ownerId, Guid tweetId, Guid? commentId = null)
        {
            if (likedByUserId == ownerId)
            {
                return;
            }

            _notificationRepository.AddNotifications([
                new LikeNotification(likedByUserId) { UserId = ownerId, TweetId = tweetId, CommentId = commentId }
            ]);
        }

        // Without this, liking and unliking again and again would fill the owner's list.
        public void RemoveLike(Guid likedByUserId, Guid tweetId, Guid? commentId = null)
        {
            _notificationRepository.DeleteLikeNotification(likedByUserId, tweetId, commentId);
        }

        public void NotifyTweet(Tweet tweet, string? previousContent = null)
        {
            var usernames = MentionParser.GetUsernames(tweet.Content);

            if (previousContent != null)
            {
                // An edit notifies only the people it adds.
                usernames.ExceptWith(MentionParser.GetUsernames(previousContent));
            }

            _notificationRepository.AddNotifications(
                BuildMentions(usernames, tweet.UserId, tweet.Id, commentId: null));
        }

        public void NotifyComment(Comment comment, Guid tweetOwnerId)
        {
            List<Notification> notifications = BuildMentions(
                MentionParser.GetUsernames(comment.Content), comment.UserId, comment.TweetId, comment.Id);

            // One comment gives one notification: a mention already tells the tweet's author.
            if (tweetOwnerId != comment.UserId && notifications.All(n => n.UserId != tweetOwnerId))
            {
                notifications.Add(new CommentNotification(comment.UserId)
                {
                    UserId = tweetOwnerId,
                    TweetId = comment.TweetId,
                    CommentId = comment.Id
                });
            }

            _notificationRepository.AddNotifications(notifications);
        }

        public NotificationPageDto GetNotifications(Guid userId, DateTime? before)
        {
            // One extra row tells us if there is a next page.
            var notifications = _notificationRepository.GetNotifications(userId, before, PageSize + 1);

            return new NotificationPageDto
            {
                Notifications = notifications.Take(PageSize).Select(n => n.ToDto()).ToList(),
                HasMore = notifications.Count > PageSize
            };
        }

        public int CountUnread(Guid userId) => _notificationRepository.CountUnread(userId);

        public bool MarkAsRead(Guid userId, Guid id) => _notificationRepository.MarkAsRead(userId, id);

        public void MarkAllAsRead(Guid userId) => _notificationRepository.MarkAllAsRead(userId);

        public bool DeleteNotification(Guid userId, Guid id) => _notificationRepository.DeleteNotification(userId, id);

        private List<Notification> BuildMentions(
            HashSet<string> usernames, Guid mentionedByUserId, Guid tweetId, Guid? commentId)
        {
            if (usernames.Count == 0)
            {
                return [];
            }

            return _userRepository.GetUsersByUsernames(usernames)
                .Where(u => u.Id != mentionedByUserId)
                .Select(u => (Notification)new MentionNotification(mentionedByUserId)
                {
                    UserId = u.Id,
                    TweetId = tweetId,
                    CommentId = commentId
                })
                .ToList();
        }
    }
}
