namespace After.Rooms;

public sealed class Room(string name, int capacity, params IEquipment[] equipment)
{
    public string Name { get; } = name;

    public int Capacity { get; } = capacity;

    public IEnumerable<string> Prepare()
    {
        return equipment.Select(item => item.Prepare(Name));
    }
}
