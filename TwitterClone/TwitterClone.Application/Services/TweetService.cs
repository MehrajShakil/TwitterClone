using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Mappings;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Services
{
    public class TweetService : ITweetService
    {
        private readonly ITweetRepository _tweetRepository;
        private readonly IUserRepository _userRepository;
        private readonly ILikeRepository _likeRepository;
        private readonly IBookmarkRepository _bookmarkRepository;
        private readonly IRetweetRepository _retweetRepository;
        private readonly ICommentRepository _commentRepository;
        private readonly INotificationService _notificationService;

        public TweetService(
            ITweetRepository tweetRepository,
            IUserRepository userRepository,
            ILikeRepository likeRepository,
            IBookmarkRepository bookmarkRepository,
            IRetweetRepository retweetRepository,
            ICommentRepository commentRepository,
            INotificationService notificationService)
        {
            _tweetRepository = tweetRepository;
            _userRepository = userRepository;
            _likeRepository = likeRepository;
            _bookmarkRepository = bookmarkRepository;
            _retweetRepository = retweetRepository;
            _commentRepository = commentRepository;
            _notificationService = notificationService;
        }

        public TweetDto? CreateTweet(Guid userId, CreateTweetDto createTweetDto)
        {
            if (!IsValidContent(createTweetDto.Content))
            {
                return null;
            }

            var user = _userRepository.GetUserById(userId);

            if (user == null)
            {
                return null;
            }

            var createdTweet = _tweetRepository.AddTweet(
                new Tweet(user.Id, createTweetDto.Content.Trim()));

            _notificationService.NotifyTweet(createdTweet);

            return createdTweet.ToDto();
        }

        public TweetDto? GetTweetById(Guid currentUserId, Guid id)
        {
            var tweet = _tweetRepository.GetTweetById(id);

            return tweet == null ? null : ToDtos(currentUserId, [tweet]).Single();
        }

        public TweetChangeResult UpdateTweet(
            Guid currentUserId, Guid id, UpdateTweetDto updateTweetDto, out TweetDto? updatedTweet)
        {
            updatedTweet = null;
            var tweet = _tweetRepository.GetTweetById(id);

            if (tweet == null)
            {
                return TweetChangeResult.NotFound;
            }

            if (tweet.UserId != currentUserId)
            {
                return TweetChangeResult.Forbidden;
            }

            // [ApiController] has already validated the content.
            var previousContent = tweet.Content;
            tweet.Content = updateTweetDto.Content.Trim();
            tweet.MarkAsModified();

            _tweetRepository.UpdateTweet(tweet);
            _notificationService.NotifyTweet(tweet, previousContent);

            updatedTweet = ToDtos(currentUserId, [tweet]).Single();
            return TweetChangeResult.Done;
        }

        public TweetChangeResult DeleteTweet(Guid currentUserId, Guid id)
        {
            var tweet = _tweetRepository.GetTweetById(id);

            if (tweet == null)
            {
                return TweetChangeResult.NotFound;
            }

            if (tweet.UserId != currentUserId)
            {
                return TweetChangeResult.Forbidden;
            }

            // Likes, bookmarks and retweets can't outlive the tweet they point at.
            // Comments and their likes go too: the database cascades the delete.
            _likeRepository.DeleteLikesByTweetId(id);
            _bookmarkRepository.DeleteBookmarksByTweetId(id);
            _retweetRepository.DeleteRetweetsByTweetId(id);

            _tweetRepository.DeleteTweet(tweet);
            return TweetChangeResult.Done;
        }

        private static bool IsValidContent(string content)
        {
            return !string.IsNullOrWhiteSpace(content) && content.Length <= Tweet.MaxContentLength;
        }

        public List<TweetDto> GetTweets(Guid currentUserId, Guid? userId)
        {
            var tweets = userId.HasValue
                ? _tweetRepository.GetTweetsByUserId(userId.Value)
                : _tweetRepository.GetTweets();

            return ToDtos(currentUserId, tweets.OrderByDescending(t => t.CreatedAt).ToList());
        }

        public FeedPageDto GetFeed(Guid currentUserId, int page, int pageSize)
        {
            var tweets = _tweetRepository.GetFeed((page - 1) * pageSize, pageSize + 1); // one extra row tells us if there is a next page

            return new FeedPageDto
            {
                Tweets = ToDtos(currentUserId, tweets.Take(pageSize).ToList()),
                Page = page,
                PageSize = pageSize,
                HasMore = tweets.Count > pageSize
            };
        }

        // Adds counts to many tweets with 3 queries in total (not 3 per tweet).
        private List<TweetDto> ToDtos(Guid currentUserId, List<Tweet> tweets)
        {
            var ids = tweets.Select(t => t.Id).ToList();
            var likeCounts = _likeRepository.CountLikes(ids);
            var commentCounts = _commentRepository.CountComments(ids);
            var likedIds = _likeRepository.GetLikedTweetIds(currentUserId, ids);

            return tweets.Select(t =>
            {
                var dto = t.ToDto();
                dto.LikeCount = likeCounts.GetValueOrDefault(t.Id);
                dto.CommentCount = commentCounts.GetValueOrDefault(t.Id);
                dto.LikedByMe = likedIds.Contains(t.Id);
                return dto;
            }).ToList();
        }
    }
}
