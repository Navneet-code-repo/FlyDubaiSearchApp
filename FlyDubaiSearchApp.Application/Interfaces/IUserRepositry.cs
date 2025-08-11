using FlyDubaiSearchApp.DomainModel.Entities;

namespace FlyDubaiSearchApp.Application.Interfaces
{
    public interface IUserRepository
    {
        Task CreateUserAsync(User user);
        Task<User> GetByUsernameAsync(string username);
        Task UpdateTokenAsync(User user);
    }
}
