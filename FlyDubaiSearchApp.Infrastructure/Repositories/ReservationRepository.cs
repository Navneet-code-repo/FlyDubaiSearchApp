using FlyDubaiSearchApp.Application.Interfaces;
using FlyDubaiSearchApp.DomainModel.Entities;
using FlyDubaiSearchApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FlyDubaiSearchApp.Infrastructure.Repositories
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly AppDbContext _context;

        public ReservationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Reservation> CreateReservationAsync(Reservation reservation, CancellationToken cancellationToken)
        {
            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync(cancellationToken);
            return reservation;
        }
        public async Task<IEnumerable<Reservation>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            return await _context.Reservations
                .Where(r => r.UserId == userId)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
    }
}
