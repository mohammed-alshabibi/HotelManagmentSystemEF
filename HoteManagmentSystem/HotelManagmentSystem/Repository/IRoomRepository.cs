using HotelManagmentSystem.Model;

namespace HotelManagmentSystem.Repository
{
    public interface IRoomRepository
    {
        void AddRoom(Room room);
        List<Room> GetAllRooms();
        Room GetRoomById(int id);
        Room GetRoomByNumber(int number);
        void UpdateRoom(Room room);
    }
}