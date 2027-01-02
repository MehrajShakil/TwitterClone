using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Interfaces
{
    public interface ICommentRepository
    {
        Comment AddComment(Comment comment);
        bool DeleteComment(Comment comment);
        Comment? GetCommentById(Guid id);
        List<Comment> GetCommentsByTweetId(Guid tweetId);
        Dictionary<Guid, int> CountComments(List<Guid> tweetIds);

        bool AddCommentLike(CommentLike commentLike); // false = already liked
        bool DeleteCommentLike(CommentLike commentLike);
        CommentLike? GetCommentLike(Guid commentId, Guid userId);
        int CountCommentLikes(Guid commentId);
        Dictionary<Guid, int> CountCommentLikes(List<Guid> commentIds);
        HashSet<Guid> GetLikedCommentIds(Guid userId, List<Guid> commentIds);
    }
}


