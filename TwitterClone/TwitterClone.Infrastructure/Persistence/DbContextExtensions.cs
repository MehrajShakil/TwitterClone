using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace TwitterClone.Infrastructure.Persistence
{
    internal static class DbContextExtensions
    {
        // Two likes sent at the same moment can both pass the "already liked?" check.
        // The unique index then rejects the second one. The like exists, which is what
        // the user wanted, so that isn't an error. Every other failure still throws.
        // Returns false if the row already existed.
        public static bool SaveChangesIgnoringDuplicate(this DbContext context, object added)
        {
            try
            {
                context.SaveChanges();
                return true;
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                // Stop tracking the rejected row, or the next SaveChanges sends it again.
                context.Entry(added).State = EntityState.Detached;
                return false;
            }
        }
    }
}
