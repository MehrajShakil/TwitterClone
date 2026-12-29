using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TwitterClone.Api.Extensions;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;

namespace TwitterClone.Api.Controllers
{

    // api/likes
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LikesController : ControllerBase
    {

        private readonly ILikeService _likeService;

        public LikesController(
            ILikeService likeService)
        {
            _likeService = likeService;
        }


        // GET /api/likes?userId={userId}&tweetId={tweetId}
        [HttpGet]
        [ProducesResponseType(typeof(List<LikeDto>), StatusCodes.Status200OK)]
        public IActionResult GetLikes([FromQuery] Guid? userId, [FromQuery] Guid? tweetId)
        {
            return Ok(_likeService.GetLikes(userId, tweetId));
        }

        // GET /api/likes/{id}
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(LikeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetLikeById([FromRoute] Guid id)
        {
            var like = _likeService.GetLikeById(id);

            if (like == null)
            {
                return NotFound();
            }

            return Ok(like);
        }

        // POST /api/tweets/{tweetId}/like
        [HttpPost("/api/tweets/{tweetId:guid}/like")]
        [ProducesResponseType(typeof(LikeSummaryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult LikeTweet([FromRoute] Guid tweetId)
        {
            var summary = _likeService.LikeTweet(User.GetUserId(), tweetId);

            if (summary == null)
            {
                return NotFound();
            }

            return Ok(summary);
        }

        // DELETE /api/tweets/{tweetId}/like
        [HttpDelete("/api/tweets/{tweetId:guid}/like")]
        [ProducesResponseType(typeof(LikeSummaryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UnlikeTweet([FromRoute] Guid tweetId)
        {
            var summary = _likeService.UnlikeTweet(User.GetUserId(), tweetId);

            if (summary == null)
            {
                return NotFound();
            }

            return Ok(summary);
        }
    }
}
