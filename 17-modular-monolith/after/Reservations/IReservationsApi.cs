namespace Reservations;

// The public surface of the module.
public interface IReservationsApi
{
    Guid Reserve(string roomName, int capacity, int attendees);

    BookingSummary? Find(Guid id);

    bool TryChangeAttendees(Guid id, int attendees);
}
