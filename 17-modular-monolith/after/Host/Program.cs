using System.Reflection;
using Catering;
using Reservations;

var reservations = ReservationsModule.Create();
var catering = CateringModule.Create(reservations);

var berlin = reservations.Reserve("Berlin", capacity: 12, attendees: 12);
Console.WriteLine(catering.Order(berlin, 14, "vegan"));
Console.WriteLine($"Attendees: {reservations.Find(berlin)!.Attendees}");

foreach (var module in new[] { typeof(IReservationsApi).Assembly, typeof(ICateringApi).Assembly })
{
    var publicTypes = module.GetExportedTypes().Select(t => t.Name).Order();
    Console.WriteLine($"{module.GetName().Name} exposes: {string.Join(", ", publicTypes)}");
}
