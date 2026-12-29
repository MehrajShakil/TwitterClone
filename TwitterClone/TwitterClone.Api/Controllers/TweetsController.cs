using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TwitterClone.Api.Extensions;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;

namespace TwitterClone.Api.Controllers
{

    // api/tweets
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TweetsController : ControllerBase
    {

        private readonly ITweetService _tweetService;

        public TweetsController(
            ITweetService tweetService)
        {
            _tweetService = tweetService;
        }


        // GET /api/tweets?userId={userId}
        [HttpGet]
        [ProducesResponseType(typeof(List<TweetDto>), StatusCodes.Status200OK)]
        public IActionResult GetTweets([FromQuery] Guid? userId)
        {
            return Ok(_tweetService.GetTweets(User.GetUserId(), userId));
        }

        // GET /api/tweets/{id}
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TweetDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetTweetById([FromRoute] Guid id)
        {
            var tweet = _tweetService.GetTweetById(User.GetUserId(), id);

            if (tweet == null)
            {
                return NotFound();
            }

            return Ok(tweet);
        }

        // POST /api/tweets
        [HttpPost]
        [ProducesResponseType(typeof(TweetDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult CreateTweet([FromBody] CreateTweetDto createTweetDto)
        {
            var createdTweet = _tweetService.CreateTweet(User.GetUserId(), createTweetDto);

            if (createdTweet == null)
            {
                // Content is already validated by [ApiController], so the only failure left is an unknown user.
                return BadRequest($"User '{User.GetUserId()}' does not exist.");
            }

            return CreatedAtAction(nameof(GetTweetById), new { id = createdTweet.Id }, createdTweet);
        }

        [HttpGet("feed")]
        [ProducesResponseType(typeof(FeedPageDto), StatusCodes.Status200OK)]
        public IActionResult GetFeed([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            return Ok(_tweetService.GetFeed(User.GetUserId(), page, pageSize));
        }


        // PUT /api/tweets/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(TweetDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UpdateTweet([FromRoute] Guid id, [FromBody] UpdateTweetDto updateTweetDto)
        {
            var result = _tweetService.UpdateTweet(User.GetUserId(), id, updateTweetDto, out var tweet);

            return result switch
            {
                TweetChangeResult.NotFound => NotFound(),
                TweetChangeResult.Forbidden => Forbid(),
                _ => Ok(tweet),
            };
        }

        // DELETE /api/tweets/{id}
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteTweet([FromRoute] Guid id)
        {
            return _tweetService.DeleteTweet(User.GetUserId(), id) switch
            {
                TweetChangeResult.NotFound => NotFound(),
                TweetChangeResult.Forbidden => Forbid(),
                _ => NoContent(),
            };
        }
    }
}
