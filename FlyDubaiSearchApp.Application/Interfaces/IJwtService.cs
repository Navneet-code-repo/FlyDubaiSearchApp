using FlyDubaiSearchApp.DomainModel.Entities;

namespace FlyDubaiSearchApp.Application.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
