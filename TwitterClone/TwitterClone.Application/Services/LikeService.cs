using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Mappings;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Services
{
    public class LikeService : ILikeService
    {
        private readonly ILikeRepository _likeRepository;
        private readonly IUserRepository _userRepository;
        private readonly ITweetRepository _tweetRepository;
        private readonly INotificationService _notificationService;

        public LikeService(
            ILikeRepository likeRepository,
            IUserRepository userRepository,
            ITweetRepository tweetRepository,
            INotificationService notificationService)
        {
            _likeRepository = likeRepository;
            _userRepository = userRepository;
            _tweetRepository = tweetRepository;
            _notificationService = notificationService;
        }

        public LikeDto? GetLikeById(Guid id)
        {
            var like = _likeRepository.GetLikeById(id);

            return like?.ToDto();
        }

        public List<LikeDto> GetLikes(Guid? userId, Guid? tweetId)
        {
            return _likeRepository.GetLikes(userId, tweetId)
                .OrderByDescending(l => l.CreatedAt)
                .Select(l => l.ToDto())
                .ToList();
        }

        public LikeSummaryDto? LikeTweet(Guid userId, Guid tweetId)
        {
            var user = _userRepository.GetUserById(userId);
            var tweet = _tweetRepository.GetTweetById(tweetId);

            if (user == null || tweet == null || !tweet.CanBeLiked())
            {
                return null;
            }

            // Liking twice changes nothing.
            if (_likeRepository.GetLikeByUserAndTweet(userId, tweetId) == null &&
                _likeRepository.AddLike(new Like { UserId = userId, TweetId = tweetId }))
            {
                _notificationService.NotifyLike(userId, tweet.UserId, tweetId);
            }

            return Summary(userId, tweetId);
        }

        public LikeSummaryDto? UnlikeTweet(Guid userId, Guid tweetId)
        {
            if (_tweetRepository.GetTweetById(tweetId) == null)
            {
                return null;
            }

            var like = _likeRepository.GetLikeByUserAndTweet(userId, tweetId);

            if (like != null)
            {
                _likeRepository.DeleteLike(like);
                _notificationService.RemoveLike(userId, tweetId);
            }

            return Summary(userId, tweetId);
        }

        private LikeSummaryDto Summary(Guid userId, Guid tweetId)
        {
            return new LikeSummaryDto
            {
                TargetId = tweetId,
                LikeCount = _likeRepository.CountLikes(tweetId),
                LikedByMe = _likeRepository.GetLikeByUserAndTweet(userId, tweetId) != null
            };
        }

    }
}
