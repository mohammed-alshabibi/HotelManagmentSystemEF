using HotelManagmentSystem.Model;

namespace HotelManagmentSystem.Repository
{
    public interface IBookingRepository
    {
        void AddBooking(Booking booking);
        List<Booking> GetAllBookings();
        Booking GetBookingById(int id);
        List<Booking> GetBookingsByGuestId(int guestId);
    }
}