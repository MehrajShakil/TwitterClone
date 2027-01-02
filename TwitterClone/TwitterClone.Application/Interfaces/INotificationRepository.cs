using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Interfaces
{
    public interface INotificationRepository
    {
        void AddNotifications(IEnumerable<Notification> notifications);
        List<Notification> GetNotifications(Guid userId, DateTime? before, int take);
        int CountUnread(Guid userId);
        bool MarkAsRead(Guid userId, Guid id);
        int MarkAllAsRead(Guid userId);
        bool DeleteNotification(Guid userId, Guid id);
        int DeleteLikeNotification(Guid triggeredByUserId, Guid tweetId, Guid? commentId);
        int DeleteNotificationsByUserId(Guid userId);
    }
}
