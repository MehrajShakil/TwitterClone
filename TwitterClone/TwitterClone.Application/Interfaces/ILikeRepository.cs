using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Interfaces
{
    public interface ILikeRepository
    {
        bool AddLike(Like like); // false = already liked
        bool DeleteLike(Like like);
        int DeleteLikesByUserId(Guid userId);
        int DeleteLikesByTweetId(Guid tweetId);
        Like? GetLikeById(Guid id);
        Like? GetLikeByUserAndTweet(Guid userId, Guid tweetId);
        List<Like> GetLikes(Guid? userId, Guid? tweetId);
        int CountLikes(Guid tweetId);
        Dictionary<Guid, int> CountLikes(List<Guid> tweetIds);
        HashSet<Guid> GetLikedTweetIds(Guid userId, List<Guid> tweetIds);
    }
}
