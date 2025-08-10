using HotelManagmentSystem.Model;

namespace HotelManagmentSystem.Services
{
    public interface IRoomService
    {
        void AddRoom(int roomNumber, double dailyRate);
        List<Room> GetAllRooms();
        Room GetRoomByNumber(int roomNumber);
    }
}