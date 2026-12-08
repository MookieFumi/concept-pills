namespace After.Rooms;

public sealed class VideoSystem : IEquipment
{
    public string Prepare(string roomName)
    {
        return $"{roomName}: call started at https://meet.example/{roomName.ToLowerInvariant()}";
    }
}
