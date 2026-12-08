namespace After.Rooms;

public sealed class Whiteboard : IEquipment
{
    public string Prepare(string roomName)
    {
        return $"{roomName}: whiteboard captured";
    }
}
