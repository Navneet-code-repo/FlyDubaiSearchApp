using FlyDubaiSearchApp.DomainModel.Entities;

namespace FlyDubaiSearchApp.Application.Interfaces
{
    public interface IReservationRepository
    {
        Task<Reservation> CreateReservationAsync(Reservation reservation, CancellationToken cancellationToken);
        Task<IEnumerable<Reservation>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    }
}
