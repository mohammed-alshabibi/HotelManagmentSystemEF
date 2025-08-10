using HotelManagmentSystem.Model;

namespace HotelManagmentSystem.Services
{
    public interface IGuestService
    {
        void AddGuest(string name);
        List<Guest> GetAllGuests();
        Guest GetGuestByName(string name);
    }
}