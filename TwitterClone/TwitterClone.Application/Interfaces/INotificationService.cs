using TwitterClone.Application.Dtos;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Interfaces
{
    public interface INotificationService
    {
        // Called by the other services when something happens. You never get a
        // notification for your own actions.
        void NotifyLike(Guid likedByUserId, Guid ownerId, Guid tweetId, Guid? commentId = null);
        void RemoveLike(Guid likedByUserId, Guid tweetId, Guid? commentId = null);
        void NotifyTweet(Tweet tweet, string? previousContent = null);
        void NotifyComment(Comment comment, Guid tweetOwnerId);

        // Called by the API for the signed-in user.
        NotificationPageDto GetNotifications(Guid userId, DateTime? before);
        int CountUnread(Guid userId);
        bool MarkAsRead(Guid userId, Guid id);
        void MarkAllAsRead(Guid userId);
        bool DeleteNotification(Guid userId, Guid id);
    }
}
