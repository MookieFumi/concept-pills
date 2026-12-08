using Before.Catering;
using Before.Reservations;

var store = new BookingStore();
var berlin = new Booking(Guid.NewGuid(), "Berlin", capacity: 12, attendees: 12);
store.All.Add(berlin);

Console.WriteLine(new CateringService(store).Order(berlin.Id, 14, "vegan"));
Console.WriteLine($"Attendees: {berlin.Attendees}, capacity: {berlin.Capacity}");
