
namespace EventBooking.Domain.Enums
{
    public enum EventStatus
    {
        Draft = 0,
        Published = 1,
        Cancelled = 2
    }

    public enum BookingStatus
    {
        Pending = 0,
        Confirmed = 1,
        Cancelled = 2,
        Expired = 3
    }
}
