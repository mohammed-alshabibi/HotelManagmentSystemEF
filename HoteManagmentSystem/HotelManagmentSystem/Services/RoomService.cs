using System;
using System.Collections.Generic;
using HotelManagmentSystem.Model;
using HotelManagmentSystem.Repository;

namespace HotelManagmentSystem.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _repo;

        public RoomService(IRoomRepository repo)
        {
            _repo = repo;
        }

        public void AddRoom(int roomNumber, double dailyRate)
        {
            if (_repo.GetRoomByNumber(roomNumber) != null)
            {
                Console.WriteLine("Room already exists.");
                return;
            }

            if (dailyRate < 100)
            {
                Console.WriteLine("Rate must be >= 100.");
                return;
            }

            var room = new Room { RoomNumber = roomNumber, DailyRate = dailyRate, IsReserved = false };
            _repo.AddRoom(room);
            Console.WriteLine("Room added.");
        }

        public List<Room> GetAllRooms() => _repo.GetAllRooms();

        public Room GetRoomByNumber(int roomNumber) => _repo.GetRoomByNumber(roomNumber);
    }
}
