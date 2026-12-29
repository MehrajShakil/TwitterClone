using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces
{
    public interface ICommentService
    {
        List<CommentDto>? GetComments(Guid currentUserId, Guid tweetId);
        CommentDto? CreateComment(Guid userId, Guid tweetId, CreateCommentDto createCommentDto);
        DeleteCommentResult DeleteComment(Guid userId, Guid commentId);
        LikeSummaryDto? LikeComment(Guid userId, Guid commentId);
        LikeSummaryDto? UnlikeComment(Guid userId, Guid commentId);
    }

    // Three outcomes, so a bool isn't enough.
    public enum DeleteCommentResult
    {
        Deleted,
        NotFound,
        Forbidden
    }
}


