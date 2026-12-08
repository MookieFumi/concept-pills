namespace Before.Reservations;

public sealed class Booking(Guid id, string roomName, int capacity, int attendees)
{
    public Guid Id { get; } = id;

    public string RoomName { get; } = roomName;

    public int Capacity { get; } = capacity;

    public int Attendees { get; set; } = attendees;
}
