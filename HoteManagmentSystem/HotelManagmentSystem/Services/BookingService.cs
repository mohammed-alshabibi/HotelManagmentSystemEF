using System;
using System.Collections.Generic;
using HotelManagmentSystem.Model;
using HotelManagmentSystem.Repository;

namespace HotelManagmentSystem.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepo;
        private readonly IRoomRepository _roomRepo;

        public BookingService(IBookingRepository bookingRepo, IRoomRepository roomRepo)
        {
            _bookingRepo = bookingRepo;
            _roomRepo = roomRepo;
        }

        

        public void MakeBooking(int guestId, int roomId, int nights)
        {
            var room = _roomRepo.GetRoomById(roomId);
            if (room == null)
            {
                Console.WriteLine("Room not found.");
                return;
            }

            if (room.IsReserved)
            {
                Console.WriteLine("Room already reserved.");
                return;
            }

            if (nights <= 0)
            {
                Console.WriteLine("Invalid number of nights.");
                return;
            }

            double totalCost = room.DailyRate * nights;

            var booking = new Booking
            {
                GuestId = guestId,
                RoomId = roomId,
                Night = nights,
                BookingDate = DateTime.Now,
                TotalCost = totalCost
            };

            _bookingRepo.AddBooking(booking);
            room.IsReserved = true;
            _roomRepo.UpdateRoom(room);

            Console.WriteLine("Booking successful.");
        }

        public List<Booking> GetAllBookings() => _bookingRepo.GetAllBookings();
    }
}
