using FlyDubaiSearchApp.Application.Interfaces;
using FlyDubaiSearchApp.DomainModel.Entities;
using FlyDubaiSearchApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FlyDubaiSearchApp.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context) => _context = context;

        public Task<User> GetByUsernameAsync(string username) =>
            _context.Users.FirstOrDefaultAsync(u => u.Username == username);

        public Task UpdateTokenAsync(User user)
        {
            _context.Users.Update(user);
            return _context.SaveChangesAsync();
        }
        public async Task CreateUserAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }
    }
}
