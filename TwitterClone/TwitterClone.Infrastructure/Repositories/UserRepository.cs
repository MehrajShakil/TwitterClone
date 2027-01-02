using Microsoft.EntityFrameworkCore;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;
using TwitterClone.Infrastructure.Persistence;

namespace TwitterClone.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly TwitterCloneDbContext _context;

        public UserRepository(
            TwitterCloneDbContext context)
        {
            _context = context;
        }

        private readonly List<User> _users = new List<User>();

        public User AddUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();

            return user;
        }

        public User UpdateUser(User user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();
            return user;
        }

        public bool DeleteUser(User user)
        {
            return _users.Remove(user);
        }

        public User? GetUserById(Guid id)
        {
            var userQueryable = _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
                .Where(u => u.Id == id);

            var queryString = userQueryable.ToQueryString();

            return userQueryable.SingleOrDefault();
        }

        public List<User> GetUsers()
        {
            return _users.ToList();
        }

        // IMPORTANT: Lazy Loading & Eager Loading
        public User? GetUserByEmail(string email)
        {
            var userQueryable = _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
                .Where(u => u.Email == email);

            var queryString = userQueryable.ToQueryString();

            return userQueryable.SingleOrDefault();

        }

        // Ignores case. Returns only the user rows, without roles.
        public List<User> GetUsersByUsernames(IEnumerable<string> usernames)
        {
            var lowercase = usernames.Select(name => name.ToLowerInvariant()).ToList();

            return _context.Users.AsNoTracking()
                .Where(u => lowercase.Contains(u.Username.ToLower()))
                .ToList();
        }

        // Users whose username, first name or last name starts with the query.
        public List<User> SearchUsers(string query, Guid excludedUserId, int take)
        {
            var start = query.ToLowerInvariant();

            return _context.Users.AsNoTracking()
                .Where(u => u.Id != excludedUserId &&
                            (u.Username.ToLower().StartsWith(start) ||
                             u.FirstName.ToLower().StartsWith(start) ||
                             u.LastName.ToLower().StartsWith(start)))
                .OrderBy(u => u.Username)
                .Take(take)
                .ToList();
        }

        public void AddUserRole(UserRole userRole)
        {
            _context.UserRoles.Add(userRole);
            _context.SaveChanges();
        }

        public void RemoveUserRole(UserRole userRole)
        {
            _context.UserRoles.Remove(userRole);
            _context.SaveChanges();
        }
    }
}
