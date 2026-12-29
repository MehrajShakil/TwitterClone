using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;
using TwitterClone.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace TwitterClone.Infrastructure.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly TwitterCloneDbContext _context;

        public CommentRepository(TwitterCloneDbContext context)
        {
            _context = context;
        }

        public Comment AddComment(Comment comment)
        {
            _context.Comments.Add(comment);
            _context.SaveChanges();
            return comment;
        }

        public bool DeleteComment(Comment comment)
        {
            _context.Comments.Remove(comment);
            return _context.SaveChanges() > 0;
        }

        public Comment? GetCommentById(Guid id) =>
            _context.Comments.Include(c => c.User).SingleOrDefault(c => c.Id == id);

        public List<Comment> GetCommentsByTweetId(Guid tweetId) =>
            _context.Comments.AsNoTracking()
                .Include(c => c.User)
                .Where(c => c.TweetId == tweetId)
                .OrderBy(c => c.CreatedAt) // a conversation reads top to bottom
                .ToList();

        public Dictionary<Guid, int> CountComments(List<Guid> tweetIds) =>
            _context.Comments
                .Where(c => tweetIds.Contains(c.TweetId))
                .GroupBy(c => c.TweetId)
                .Select(g => new { TweetId = g.Key, Count = g.Count() })
                .ToDictionary(x => x.TweetId, x => x.Count);

        public CommentLike AddCommentLike(CommentLike commentLike)
        {
            _context.CommentLikes.Add(commentLike);
            _context.SaveChangesIgnoringDuplicate(commentLike);
            return commentLike;
        }

        // ExecuteDelete doesn't fail if another request already removed the row.
        public bool DeleteCommentLike(CommentLike commentLike) =>
            _context.CommentLikes.Where(cl => cl.Id == commentLike.Id).ExecuteDelete() > 0;

        public CommentLike? GetCommentLike(Guid commentId, Guid userId) =>
            _context.CommentLikes.FirstOrDefault(cl => cl.CommentId == commentId && cl.UserId == userId);

        public int CountCommentLikes(Guid commentId) =>
            _context.CommentLikes.Count(cl => cl.CommentId == commentId);

        public Dictionary<Guid, int> CountCommentLikes(List<Guid> commentIds) =>
            _context.CommentLikes
                .Where(cl => commentIds.Contains(cl.CommentId))
                .GroupBy(cl => cl.CommentId)
                .Select(g => new { CommentId = g.Key, Count = g.Count() })
                .ToDictionary(x => x.CommentId, x => x.Count);

        public HashSet<Guid> GetLikedCommentIds(Guid userId, List<Guid> commentIds) =>
            _context.CommentLikes
                .Where(cl => cl.UserId == userId && commentIds.Contains(cl.CommentId))
                .Select(cl => cl.CommentId)
                .ToHashSet();
    }
}


