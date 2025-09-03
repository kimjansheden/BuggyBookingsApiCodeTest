using BookingsApi.Models;

namespace BookingsApi.Services
{
    public interface IBookingService
    {
        IEnumerable<Booking> GetAll();
        Booking? GetById(int id);
        Booking Create(Booking booking);
        bool Cancel(int id);
    }
}