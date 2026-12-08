using After.Rooms;

var rooms = new[]
{
    new Room("Lisbon", 8, new VideoSystem()),
    new Room("Madrid", 6, new Whiteboard()),
    new Room("Berlin", 12, new VideoSystem(), new Whiteboard()),
};

// No subclass to guess: each piece of equipment knows how to get itself ready.
foreach (var line in rooms.SelectMany(room => room.Prepare()))
{
    Console.WriteLine(line);
}
