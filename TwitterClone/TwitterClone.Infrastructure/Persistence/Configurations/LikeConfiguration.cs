using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Persistence.Configurations
{
    public class LikeConfiguration : IEntityTypeConfiguration<Like>
    {
        public void Configure(EntityTypeBuilder<Like> builder)
        {
            builder.ToTable("likes");
            builder.HasKey(l => l.Id);

            // One like per user per tweet. The database enforces it, not only our code.
            builder.HasIndex(l => new { l.UserId, l.TweetId }).IsUnique();

            builder.HasOne<Tweet>().WithMany().HasForeignKey(l => l.TweetId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne<User>().WithMany().HasForeignKey(l => l.UserId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}


