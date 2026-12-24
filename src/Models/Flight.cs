using System.ComponentModel.DataAnnotations;

namespace AirlineBooking424.Models;

public class Flight
{
    public int Id { get; set; }
    [Required, StringLength(10)] public string Number { get; set; } = "";
    [Required, StringLength(80)] public string Origin { get; set; } = "";
    [Required, StringLength(80)] public string Destination { get; set; } = "";
    public DateTime DepartureUtc { get; set; }
    public DateTime ArrivalUtc { get; set; }
    [Range(1, 500)] public int EconomyCapacity { get; set; }
    [Range(0, 100)] public int VipCapacity { get; set; }
    [Range(0, 1000000)] public decimal EconomyFare { get; set; }
    [Range(0, 1000000)] public decimal VipFare { get; set; }
    public string Status { get; set; } = "По расписанию";
    public ICollection<BookingLeg> BookingLegs { get; set; } = new List<BookingLeg>();
}

public class Customer
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string FullName { get; set; } = "";
    [Required, EmailAddress, StringLength(120)] public string Email { get; set; } = "";
    [Required] public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "Customer";
    public int RewardPoints { get; set; }
    public int AnnualAirKilometers { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

public class Booking
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public DateTime CreatedUtc { get; set; }
    public bool RoundTrip { get; set; }
    public string ServiceClass { get; set; } = "Economy";
    public int SeatCount { get; set; }
    public bool RewardRedemption { get; set; }
    public bool RewardUpgrade { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = "Reserved";
    public ICollection<BookingLeg> Legs { get; set; } = new List<BookingLeg>();
}

public class BookingLeg
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public Booking Booking { get; set; } = null!;
    public int FlightId { get; set; }
    public Flight Flight { get; set; } = null!;
    public DateTime TravelDate { get; set; }
}
