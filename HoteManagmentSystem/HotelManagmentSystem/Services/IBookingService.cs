using HotelManagmentSystem.Model;

namespace HotelManagmentSystem.Services
{
    public interface IBookingService
    {
        List<Booking> GetAllBookings();
        void MakeBooking(int guestId, int roomId, int nights);
    }
}