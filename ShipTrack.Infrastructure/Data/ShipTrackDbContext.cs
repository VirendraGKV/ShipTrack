using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShipTrack.Domain.Entities;
using ShipTrack.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Infrastructure.Data
{

    public class ShipTrackDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        public ShipTrackDbContext(
            DbContextOptions<ShipTrackDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();

        public DbSet<Shipment> Shipments => Set<Shipment>();

        public DbSet<ShipmentStatusHistory> ShipmentStatusHistories
            => Set<ShipmentStatusHistory>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.HasOne(user => user.Customer)
                    .WithMany()
                    .HasForeignKey(user => user.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(user => user.CustomerId)
                    .IsUnique()
                    .HasFilter("[CustomerId] IS NOT NULL");
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(c => c.Id);

                entity.Property(c => c.FullName)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(c => c.Email)
                    .HasMaxLength(256)
                    .IsRequired();

                entity.Property(c => c.PhoneNumber)
                    .HasMaxLength(30)
                    .IsRequired();

                entity.HasIndex(c => c.Email);
            });

            modelBuilder.Entity<Shipment>(entity =>
            {
                entity.HasKey(s => s.Id);

                entity.Property(s => s.TrackingNumber)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.HasIndex(s => s.TrackingNumber)
                    .IsUnique();

                entity.Property(s => s.WeightKg)
                    .HasPrecision(10, 3);

                entity.Property(s => s.Status)
                    .HasConversion<int>();

                entity.HasOne(s => s.Sender)
                    .WithMany()
                    .HasForeignKey(s => s.SenderCustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.Receiver)
                    .WithMany()
                    .HasForeignKey(s => s.ReceiverCustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(s => s.StatusHistory)
                    .WithOne(h => h.Shipment)
                    .HasForeignKey(h => h.ShipmentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.Navigation(s => s.StatusHistory)
                    .HasField("_statusHistory")
                    .UsePropertyAccessMode(PropertyAccessMode.Field);
            });

            modelBuilder.Entity<ShipmentStatusHistory>(entity =>
            {
                entity.HasKey(h => h.Id);

                entity.Property(h => h.Status)
                    .HasConversion<int>();

                entity.Property(h => h.Notes)
                    .HasMaxLength(500);

                entity.Property(h => h.Location)
                    .HasMaxLength(200);

                entity.HasIndex(h => new { h.ShipmentId, h.OccurredAt });
            });
        }
    }
}
