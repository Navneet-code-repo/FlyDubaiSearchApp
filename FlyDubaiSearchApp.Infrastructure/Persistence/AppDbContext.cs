using FlyDubaiSearchApp.DomainModel.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlyDubaiSearchApp.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
