using HotelManagmentSystem.Data;
using HotelManagmentSystem.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagmentSystem.Repository
{
    class RoomRepository : IRoomRepository
    {
        private readonly HotelDbContext _context;

        public RoomRepository()
        {
            _context = new HotelDbContext();
        }

        public void AddRoom(Room room)
        {
            _context.Rooms.Add(room);
            _context.SaveChanges();
        }

        public Room GetRoomById(int id)
        {
            return _context.Rooms.Find(id);
        }

        public Room GetRoomByNumber(int number)
        {
            return _context.Rooms.FirstOrDefault(r => r.RoomNumber == number);
        }

        public List<Room> GetAllRooms()
        {
            return _context.Rooms.ToList();
        }
        public void UpdateRoom(Room room)
        {
            _context.Rooms.Update(room);
            _context.SaveChanges();
        }
    }
}
