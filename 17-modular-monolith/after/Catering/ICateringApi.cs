namespace Catering;

public interface ICateringApi
{
    string Order(Guid bookingId, int people, string menu);
}
