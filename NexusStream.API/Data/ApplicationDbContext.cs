using Microsoft.EntityFrameworkCore;
using NexusStream.API.Models;

namespace NexusStream.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Inventory> Inventory { get; set; }
        public DbSet<Bid> Bids { get; set; }
        public DbSet<Shipment> Shipments { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>()
                .HasIndex(u => u.UserName)
                .IsUnique();

            // Inventory configuration
            modelBuilder.Entity<Inventory>()
                .HasIndex(i => i.SKU)
                .IsUnique();

            // Bid relationships
            modelBuilder.Entity<Bid>()
                .HasOne(b => b.User)
                .WithMany()
                .HasForeignKey(b => b.UserID);

            modelBuilder.Entity<Bid>()
                .HasOne(b => b.Supplier)
                .WithMany()
                .HasForeignKey(b => b.SupplierID);

            modelBuilder.Entity<Bid>()
                .HasOne(b => b.Inventory)
                .WithMany()
                .HasForeignKey(b => b.ItemID);

            // Shipment relationship
            modelBuilder.Entity<Shipment>()
                .HasOne(s => s.Bid)
                .WithMany()
                .HasForeignKey(s => s.BidID);
        }
    }
}