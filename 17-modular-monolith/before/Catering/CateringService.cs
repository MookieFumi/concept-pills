using Before.Reservations;

namespace Before.Catering;

public sealed class CateringService(BookingStore bookings)
{
    public string Order(Guid bookingId, int people, string menu)
    {
        var booking = bookings.All.Single(b => b.Id == bookingId);

        // A shortcut: the capacity rule lives in reservations and nobody asks it.
        booking.Attendees = people;

        return $"Ordered {booking.Attendees} x {menu} for {booking.RoomName}";
    }
}
