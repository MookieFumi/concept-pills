namespace Reservations;

internal sealed class Booking(Guid id, string roomName, int capacity)
{
    public Guid Id { get; } = id;

    public string RoomName { get; } = roomName;

    public int Capacity { get; } = capacity;

    public int Attendees { get; private set; }

    public bool TryChangeAttendees(int attendees)
    {
        if (attendees > Capacity)
        {
            return false;
        }

        Attendees = attendees;
        return true;
    }
}
