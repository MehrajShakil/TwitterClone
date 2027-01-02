using Microsoft.EntityFrameworkCore;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;
using TwitterClone.Infrastructure.Persistence;

namespace TwitterClone.Infrastructure.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly TwitterCloneDbContext _context;

        public NotificationRepository(TwitterCloneDbContext context)
        {
            _context = context;
        }

        public void AddNotifications(IEnumerable<Notification> notifications)
        {
            _context.Notifications.AddRange(notifications);
            _context.SaveChanges();
        }

        // Newest first. `before` is the date of the last one the client has, so new
        // notifications never shift the next page.
        public List<Notification> GetNotifications(Guid userId, DateTime? before, int take) =>
            _context.Notifications.AsNoTracking()
                .Include(n => n.TriggeredByUser)
                .Include(n => n.Tweet)
                .Include(n => n.Comment)
                .Where(n => n.UserId == userId && (before == null || n.CreatedAt < before))
                .OrderByDescending(n => n.CreatedAt)
                .Take(take)
                .ToList();

        public int CountUnread(Guid userId) =>
            _context.Notifications.Count(n => n.UserId == userId && !n.IsRead);

        // Every change checks the owner, so nobody can touch someone else's notifications.
        public bool MarkAsRead(Guid userId, Guid id) =>
            SetRead(_context.Notifications.Where(n => n.Id == id && n.UserId == userId)) > 0;

        public int MarkAllAsRead(Guid userId) =>
            SetRead(_context.Notifications.Where(n => n.UserId == userId && !n.IsRead));

        public bool DeleteNotification(Guid userId, Guid id) =>
            _context.Notifications.Where(n => n.Id == id && n.UserId == userId).ExecuteDelete() > 0;

        public int DeleteLikeNotification(Guid triggeredByUserId, Guid tweetId, Guid? commentId) =>
            _context.Notifications
                .Where(n => n.Type == "Like" &&
                            n.TriggeredByUserId == triggeredByUserId &&
                            n.TweetId == tweetId &&
                            n.CommentId == commentId)
                .ExecuteDelete();

        public int DeleteNotificationsByUserId(Guid userId) =>
            _context.Notifications
                .Where(n => n.UserId == userId || n.TriggeredByUserId == userId)
                .ExecuteDelete();

        private static int SetRead(IQueryable<Notification> notifications) =>
            notifications.ExecuteUpdate(s => s
                .SetProperty(n => n.IsRead, true)
                .SetProperty(n => n.ModifiedAt, DateTime.UtcNow));
    }
}
