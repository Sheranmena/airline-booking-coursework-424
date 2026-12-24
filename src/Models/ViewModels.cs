using System.ComponentModel.DataAnnotations;

namespace AirlineBooking424.Models;

public class RegisterModel
{
    [Required, StringLength(80)] public string FullName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, MinLength(8)] public string Password { get; set; } = "";
}
public class LoginModel
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}
public class ProfileModel
{
    [Required, StringLength(80)] public string FullName { get; set; } = "";
    [Required, EmailAddress, StringLength(120)] public string Email { get; set; } = "";
}
public class BookingModel
{
    [Range(1, int.MaxValue)] public int OutboundFlightId { get; set; }
    public int? ReturnFlightId { get; set; }
    [Required] public DateTime OutboundDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    [Required] public string ServiceClass { get; set; } = "Economy";
    [Range(1, 6)] public int SeatCount { get; set; } = 1;
    public bool UseRewards { get; set; }
    public bool UpgradeWithRewards { get; set; }
}
