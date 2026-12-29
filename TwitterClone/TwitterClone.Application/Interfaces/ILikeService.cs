using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces
{
    public interface ILikeService
    {
        LikeDto? GetLikeById(Guid id);
        List<LikeDto> GetLikes(Guid? userId, Guid? tweetId);
        LikeSummaryDto? LikeTweet(Guid userId, Guid tweetId);
        LikeSummaryDto? UnlikeTweet(Guid userId, Guid tweetId);
    }
}
