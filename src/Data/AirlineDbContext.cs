using AirlineBooking424.Models;
using Microsoft.EntityFrameworkCore;

namespace AirlineBooking424.Data;

public class AirlineDbContext(DbContextOptions<AirlineDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Flight> Flights => Set<Flight>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingLeg> BookingLegs => Set<BookingLeg>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Customer>().HasIndex(x => x.Email).IsUnique();
        b.Entity<Flight>().HasIndex(x => new { x.Number, x.DepartureUtc }).IsUnique();
        b.Entity<Booking>().Property(x => x.TotalPrice).HasPrecision(12, 2);
        b.Entity<Flight>().Property(x => x.EconomyFare).HasPrecision(12, 2);
        b.Entity<Flight>().Property(x => x.VipFare).HasPrecision(12, 2);
        b.Entity<Booking>().HasOne(x => x.Customer).WithMany(x => x.Bookings).HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<BookingLeg>().HasOne(x => x.Booking).WithMany(x => x.Legs).HasForeignKey(x => x.BookingId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<BookingLeg>().HasOne(x => x.Flight).WithMany(x => x.BookingLegs).HasForeignKey(x => x.FlightId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<BookingLeg>().HasIndex(x => new { x.FlightId, x.TravelDate });
    }
}
