using Microsoft.EntityFrameworkCore;              
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;
using TwitterClone.Infrastructure.Persistence;    // TwitterCloneDbContext

public class TweetRepository : ITweetRepository
{
    private readonly TwitterCloneDbContext _context;

    public TweetRepository(TwitterCloneDbContext context)
    {
        _context = context;
    }

    public Tweet AddTweet(Tweet tweet)
    {
        _context.Tweets.Add(tweet);
        _context.SaveChanges();
        return tweet;
    }

    public Tweet UpdateTweet(Tweet tweet)
    {
        _context.Tweets.Update(tweet);
        _context.SaveChanges();
        return tweet;
    }

    public bool DeleteTweet(Tweet tweet)
    {
        _context.Tweets.Remove(tweet);
        return _context.SaveChanges() > 0;
    }

    public int DeleteTweetsByUserId(Guid userId)
    {
        return _context.Tweets.Where(t => t.UserId == userId).ExecuteDelete();
    }

    public Tweet? GetTweetById(Guid id)
    {
        return _context.Tweets
            .Include(t => t.User)
            .SingleOrDefault(t => t.Id == id);
    }

    public List<Tweet> GetTweets()
    {
        return _context.Tweets.Include(t => t.User).ToList();
    }
    public List<Tweet> GetTweetsByUserId(Guid userId)
    {
        return _context.Tweets
            .Include(t => t.User)
            .Where(t => t.UserId == userId)
            .ToList();
    }

    public List<Tweet> GetFeed(int skip, int take)
    {
        return _context.Tweets
            .AsNoTracking()
            .Include(t => t.User)
            .OrderByDescending(t => t.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToList();
    }

}