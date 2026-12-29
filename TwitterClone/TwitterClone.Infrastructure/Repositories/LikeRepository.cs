using Microsoft.EntityFrameworkCore; // AsNoTracking, ExecuteDelete
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;
using TwitterClone.Infrastructure.Persistence;

namespace TwitterClone.Infrastructure.Repositories
{
    public class LikeRepository : ILikeRepository
    {
        private readonly TwitterCloneDbContext _context;

        public LikeRepository(TwitterCloneDbContext context)
        {
            _context = context;
        }

        public Like AddLike(Like like)
        {
            _context.Likes.Add(like);
            _context.SaveChangesIgnoringDuplicate(like);
            return like;
        }

        // ExecuteDelete doesn't fail if another request already removed the row.
        public bool DeleteLike(Like like) =>
            _context.Likes.Where(l => l.Id == like.Id).ExecuteDelete() > 0;

        public int DeleteLikesByUserId(Guid userId) =>
            _context.Likes.Where(l => l.UserId == userId).ExecuteDelete();

        public int DeleteLikesByTweetId(Guid tweetId) =>
            _context.Likes.Where(l => l.TweetId == tweetId).ExecuteDelete();

        public Like? GetLikeById(Guid id) =>
            _context.Likes.SingleOrDefault(l => l.Id == id);

        public Like? GetLikeByUserAndTweet(Guid userId, Guid tweetId) =>
            _context.Likes.FirstOrDefault(l => l.UserId == userId && l.TweetId == tweetId);

        public List<Like> GetLikes(Guid? userId, Guid? tweetId) =>
            _context.Likes.AsNoTracking()
                .Where(l => (userId == null || l.UserId == userId) &&
                            (tweetId == null || l.TweetId == tweetId))
                .ToList();

        public int CountLikes(Guid tweetId) =>
            _context.Likes.Count(l => l.TweetId == tweetId);

        // tweet id -> like count, for many tweets in ONE query (GROUP BY).
        public Dictionary<Guid, int> CountLikes(List<Guid> tweetIds) =>
            _context.Likes
                .Where(l => tweetIds.Contains(l.TweetId))
                .GroupBy(l => l.TweetId)
                .Select(g => new { TweetId = g.Key, Count = g.Count() })
                .ToDictionary(x => x.TweetId, x => x.Count);

        // Which of these tweets has this user liked? Also ONE query.
        public HashSet<Guid> GetLikedTweetIds(Guid userId, List<Guid> tweetIds) =>
            _context.Likes
                .Where(l => l.UserId == userId && tweetIds.Contains(l.TweetId))
                .Select(l => l.TweetId)
                .ToHashSet();
    }
}


