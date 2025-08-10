using HotelManagmentSystem.Model;

namespace HotelManagmentSystem.Repository
{
    public interface IGuestRepository
    {
        void AddGuest(Guest guest);
        List<Guest> GetAllGuests();
        Guest GetGuestById(int id);
        Guest GetGuestByName(string name);
    }
}