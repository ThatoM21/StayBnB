using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StayBnB.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace StayBnB.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<HostProperty> HostProperties => Set<HostProperty>();
    public DbSet<PropertyImage> PropertyImages => Set<PropertyImage>();
    public DbSet<HostApplication> HostApplications => Set<HostApplication>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Amenity> Amenities => Set<Amenity>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
    public DbSet<CheckInProcess> CheckInProcesses => Set<CheckInProcess>();
    public DbSet<GuestCheckIn> GuestCheckIns => Set<GuestCheckIn>();
    public DbSet<GuestDocument> GuestDocuments => Set<GuestDocument>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // configuring decimal data types and precision based on the ERD schema
        builder.Entity<HostProperty>().Property(p => p.PricePerNight).HasPrecision(18, 2);
        builder.Entity<Booking>().Property(b => b.TotalPrice).HasPrecision(18, 2);
        builder.Entity<Payment>().Property(p => p.Amount).HasPrecision(18, 2);

        // to prevent alot of cascade deletes, we will configure the relationships to restrict delete behavior
        builder.Entity<Booking>()
        .HasOne(b => b.Property)
        .WithMany(p => p.Bookings)
        .HasForeignKey(b => b.PropertyId)
        .OnDelete(DeleteBehavior.Restrict);

        // prevents cascade delete from HostProperty to HostApplication, allowing HostApplications to remain even if the associated HostProperty is deleted
        builder.Entity<HostApplication>()
        .HasOne(ha => ha.Property)
        .WithMany()
        .HasForeignKey(ha => ha.PropertyId)
        .OnDelete(DeleteBehavior.Restrict);

        // prevents multiple cascade paths conflict on Reviews -> HostProperty
        builder.Entity<Review>()
         .HasOne(r => r.Property)
         .WithMany()
         .HasForeignKey(r => r.PropertyId)
         .OnDelete(DeleteBehavior.Restrict);

        // Prevent multiple cascade paths conflict on WishlistItems -> HostProperty
        builder.Entity<WishlistItem>()
        .HasOne(w => w.Property)
        .WithMany()
        .HasForeignKey(w => w.PropertyId)
        .OnDelete(DeleteBehavior.Restrict);

        // Prevent multiple cascade paths conflict on GuestCheckIns -> CheckInProcess
        builder.Entity<GuestCheckIn>()
        .HasOne(g => g.CheckInProcess)
        .WithMany()
        .HasForeignKey(g => g.CheckinProcessId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}
