using Hotelmanagement.Domain.Entities;
using Hotelmanagement.Domain.Entities.Guests;
using Hotelmanagement.Domain.Entities.Properties;
using Hotelmanagement.Domain.Entities.Reservations;
using Hotelmanagement.Domain.Entities.Restaurants;
using Hotelmanagement.Domain.Entities.Rooms;
using Hotelmanagement.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Hotelmanagement.Infrastructure.Data
{
    public sealed class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<HotelCategory> HotelCategories { get; set; } = null!;
        public DbSet<Hotel> Hotels { get; set; } = null!;
        public DbSet<RoomCategory> RoomCategories { get; set; } = null!;
        public DbSet<Room> Rooms { get; set; } = null!;
       

        public DbSet<Guest> Guests { get; set; } = null!;
        public DbSet<Reservation> Reservations { get; set; } = null!;
        public DbSet<ReservationGroup> ReservationGroups { get; set; } = null!;
        public DbSet<ReservationAdditionalRequirement> ReservationAdditionalRequirements { get; set; } = null!;
        public DbSet<ReservationRequirementMapping> ReservationRequirementMappings { get; set; } = null!;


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
        public DbSet<UserPasswordHistory> UserPasswordHistories { get; set; } = null!;
        public DbSet<EmailVerification> EmailVerifications { get; set; } = null!;
        


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // --- 1. User & Identity Management ---
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users"); // Maps to dbo.Users
                entity.HasKey(e => e.Id).HasName("PRIMARY");
                entity.Property(e => e.Id).HasColumnName("UserID");
                entity.HasIndex(u => u.EmailAddress).IsUnique();

                entity.HasOne(u => u.UsersDetails)
                      .WithOne(ud => ud.User)
                      .HasForeignKey<UsersDetail>(ud => ud.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.ToTable("UserRole");
                entity.HasKey(e => e.RoleId).HasName("PRIMARY");
                entity.Property(e => e.RoleId).HasColumnName("RoleId");
            });

            modelBuilder.Entity<UsersDetail>(entity =>
            {
                entity.ToTable("UsersDetail");
                entity.HasKey(r => r.Id);
            });

            modelBuilder.Entity<UserPasswordHistory>(entity =>
            {
                entity.ToTable("UserPasswordHistory");
                entity.HasKey(r => r.Id);
            });

            // --- 2. Hotel & Room Structure ---
            modelBuilder.Entity<HotelCategory>(entity =>
            {
                entity.ToTable("HotelCategories");
                entity.HasKey(r => r.Id);
            });

            modelBuilder.Entity<Hotel>(entity =>
            {
                entity.ToTable("Hotels");
                entity.HasKey(h => h.Id);
                entity.HasIndex(h => h.Code).IsUnique();
                entity.Property(h => h.Name).IsRequired().HasMaxLength(200);
                entity.Property(h => h.Address).HasMaxLength(500);
                entity.HasMany(h => h.Rooms).WithOne(r => r.Hotel!).HasForeignKey(r => r.HotelId);
            });

            modelBuilder.Entity<RoomCategory>(entity =>
            {
                entity.ToTable("RoomCategories");
                entity.HasKey(r => r.Id);
                entity.Property(rc => rc.BasePrice).HasPrecision(18, 2);
            });

            modelBuilder.Entity<Room>(entity =>
            {
                entity.ToTable("Rooms");
                entity.HasKey(r => r.Id);
                entity.HasIndex(r => new { r.HotelId, r.RoomNumber }).IsUnique();
                entity.Property(r => r.PricePerNight).HasPrecision(18, 2);          
  
                entity.Property(r => r.RoomNumber).IsRequired().HasMaxLength(50);
                entity.Property(r => r.CategoryId).IsRequired();
                entity.Property(r => r.PricePerNight).HasColumnType("decimal(18,2)");
            });

            // --- 3. Guests & Reservations ---
            modelBuilder.Entity<Guest>(entity =>
            {
                entity.ToTable("Guests");
                entity.HasIndex(g => g.Email).IsUnique();
            });

            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.ToTable("Reservations");
                entity.HasIndex(r => r.Code).IsUnique();
                entity.Property(r => r.TotalPrice).HasPrecision(18, 2);

                entity.HasKey(r => r.Id);
                entity.Property(r => r.Code).IsRequired().HasMaxLength(100);
                entity.HasIndex(r => r.Code).IsUnique();
                // b.HasOne(r => r.GuestName).WithMany(g => g.Reservations!).HasForeignKey(r => r.GuestId);
                entity.HasOne(r => r.Room).WithMany().HasForeignKey(r => r.RoomId);
                entity.Property(r => r.TotalPrice).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<ReservationGroup>(entity =>
            {
                entity.ToTable("ReservationGroups");
                entity.HasKey(r => r.Id);
            });

            modelBuilder.Entity<ReservationAdditionalRequirement>(entity =>
            {
                entity.ToTable("ReservationAdditionalRequirements");
                entity.HasKey(r => r.Id);
            });

            modelBuilder.Entity<ReservationRequirementMapping>(entity =>
            {
                entity.ToTable("ReservationRequirementMappings");
                entity.HasKey(r => r.Id);
            });

            // --- 4. Advanced PMS Modules ---
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.ToTable("Invoices");
                entity.HasKey(r => r.Id);
                entity.Property(i => i.TotalAmount).HasPrecision(18, 2);
            });

            modelBuilder.Entity<RatePlan>(entity =>
            {
                entity.ToTable("RatePlans");
                entity.HasKey(r => r.Id);
            });

            // --- 5. Security & Verification ---
            modelBuilder.Entity<PasswordResetToken>(entity =>
            {
                entity.ToTable("PasswordResetToken");
                entity.HasKey(r => r.TokenId);
            });

            modelBuilder.Entity<EmailVerification>(entity =>
            {
                entity.ToTable("EmailVerification");
                entity.HasKey(r => r.Id);
            });
 

            base.OnModelCreating(modelBuilder);
        }

    }
}
