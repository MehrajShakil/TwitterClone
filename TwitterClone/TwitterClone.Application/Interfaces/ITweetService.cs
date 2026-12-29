using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces
{
    public interface ITweetService
    {
        TweetDto? CreateTweet(Guid userId, CreateTweetDto createTweetDto);
        TweetDto? GetTweetById(Guid currentUserId, Guid id);
        TweetChangeResult UpdateTweet(Guid currentUserId, Guid id, UpdateTweetDto updateTweetDto, out TweetDto? updatedTweet);
        TweetChangeResult DeleteTweet(Guid currentUserId, Guid id);
        List<TweetDto> GetTweets(Guid currentUserId, Guid? userId);
        FeedPageDto GetFeed(Guid currentUserId, int page, int pageSize);
    }

    // The result of editing or deleting a tweet. Only its author may do either.
    public enum TweetChangeResult
    {
        Done,
        NotFound,
        Forbidden
    }
}
