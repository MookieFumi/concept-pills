using Reservations;

namespace Catering;

internal sealed class CateringApi(IReservationsApi reservations) : ICateringApi
{
    public string Order(Guid bookingId, int people, string menu)
    {
        if (!reservations.TryChangeAttendees(bookingId, people))
        {
            return $"{people} people do not fit: nothing ordered";
        }

        return $"Ordered {people} x {menu}";
    }
}
