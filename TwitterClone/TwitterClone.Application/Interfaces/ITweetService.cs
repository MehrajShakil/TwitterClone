using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces
{
    public interface ITweetService
    {
        TweetDto? CreateTweet(Guid userId, CreateTweetDto createTweetDto);
        TweetDto? GetTweetById(Guid id);
        List<TweetDto> GetTweets(Guid? userId);
        TweetDto? UpdateTweet(Guid id, UpdateTweetDto updateTweetDto);
        bool DeleteTweet(Guid id);
        FeedPageDto GetFeed(int page, int pageSize);
    }
}
