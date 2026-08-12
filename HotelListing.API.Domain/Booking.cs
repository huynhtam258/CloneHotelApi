using HotelListing.API.Common.Enums;

namespace HotelListing.API.Domain;

public class Booking
{
    public int Id { get; set; }
    public required int HotelId { get; set; }
    public required Hotel? Hotel { get; set; }
    public required string UserId { get; set; }
    public ApplicationUser? User {  get; set; }
    public DateOnly CheckIn { get; set; }
    public DateOnly Checkout {  get; set; }
    public int Guest {  get; set; }
    public decimal TotalPrice {  get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
}
