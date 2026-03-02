using event_maker_backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace event_maker_backend.Infrastructure.Data
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<User> Users { get; set; }
        public DbSet<Event> Events => Set<Event>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EventLegion>()
                .HasKey(x => new { x.EventId, x.LegioesId });

            modelBuilder.Entity<EventLegion>()
                .HasOne(x => x.Event)
                .WithMany(e => e.EventLegions)
                .HasForeignKey(x => x.EventId);

            modelBuilder.Entity<EventLegion>()
                .HasOne(x => x.Legioes)
                .WithMany()
                .HasForeignKey(x => x.LegioesId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
