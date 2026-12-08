namespace Reservations;

internal sealed class ReservationsApi : IReservationsApi
{
    private readonly Dictionary<Guid, Booking> _bookings = [];

    public Guid Reserve(string roomName, int capacity, int attendees)
    {
        var booking = new Booking(Guid.NewGuid(), roomName, capacity);

        if (!booking.TryChangeAttendees(attendees))
        {
            throw new ArgumentOutOfRangeException(nameof(attendees));
        }

        _bookings[booking.Id] = booking;
        return booking.Id;
    }

    public BookingSummary? Find(Guid id)
    {
        return _bookings.TryGetValue(id, out var b) ? new BookingSummary(b.Id, b.RoomName, b.Capacity, b.Attendees) : null;
    }

    public bool TryChangeAttendees(Guid id, int attendees)
    {
        return _bookings.TryGetValue(id, out var b) && b.TryChangeAttendees(attendees);
    }
}
