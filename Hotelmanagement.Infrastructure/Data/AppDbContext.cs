using Microsoft.EntityFrameworkCore;
using Hotelmanagement.Domain.Entities;

namespace Hotelmanagement.Infrastructure.Data
{
    public sealed class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Hotel> Hotels { get; set; } = null!;
        public DbSet<Room> Rooms { get; set; } = null!;
        public DbSet<Guest> Guests { get; set; } = null!;
        public DbSet<Reservation> Reservations { get; set; } = null!;
        public DbSet<RatePlan> RatePlans { get; set; } = null!;
        public DbSet<Invoice> Invoices { get; set; } = null!;
        public DbSet<Channel> Channels { get; set; } = null!;
        public DbSet<ChannelRoomMap> ChannelRoomMaps { get; set; } = null!;
        public DbSet<Season> Seasons { get; set; } = null!;
        public DbSet<Promotion> Promotions { get; set; } = null!;
        public DbSet<RestaurantOrder> RestaurantOrders { get; set; } = null!;
        public DbSet<Table> Tables { get; set; } = null!;


        public DbSet<User> Users { get; set; } = null!;
        public DbSet<UserRole> UserRoles { get; set; } = null!;
        public DbSet<UsersDetail> UsersDetails { get; set; } = null!;



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Hotel>(b =>
            {
                b.HasKey(h => h.Id);
                b.Property(h => h.Name).IsRequired().HasMaxLength(200);
                b.Property(h => h.Address).HasMaxLength(500);
                b.HasMany(h => h.Rooms).WithOne(r => r.Hotel!).HasForeignKey(r => r.HotelId);
            });

            modelBuilder.Entity<Room>(b =>
            {
                b.HasKey(r => r.Id);
                b.Property(r => r.Number).IsRequired().HasMaxLength(50);
                b.Property(r => r.Type).HasMaxLength(100);
                b.Property(r => r.PricePerNight).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<Reservation>(b =>
            {
                b.HasKey(r => r.Id);
                b.Property(r => r.Code).IsRequired().HasMaxLength(100);
                b.HasIndex(r => r.Code).IsUnique();
                b.HasOne(r => r.Guest).WithMany(g => g.Reservations!).HasForeignKey(r => r.GuestId);
                b.HasOne(r => r.Room).WithMany().HasForeignKey(r => r.RoomId);
                b.Property(r => r.TotalPrice).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<Invoice>(b =>
            {
                b.HasKey(i => i.Id);
                b.Property(i => i.TotalAmount).HasColumnType("decimal(18,2)");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
