using HotelManagmentSystem.Data;
using HotelManagmentSystem.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagmentSystem.Repository
{
    class BookingRepository : IBookingRepository
    {
        private readonly HotelDbContext _context;

        public BookingRepository()
        {
            _context = new HotelDbContext();
        }

        public void AddBooking(Booking booking)
        {
            _context.Bookings.Add(booking);
            _context.SaveChanges();
        }

        public Booking GetBookingById(int id)
        {
            return _context.Bookings
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .FirstOrDefault(b => b.BookingId == id);
        }

        public List<Booking> GetAllBookings()
        {
            return _context.Bookings
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .ToList();
        }

        public List<Booking> GetBookingsByGuestId(int guestId)
        {
            return _context.Bookings
                .Where(b => b.GuestId == guestId)
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .ToList();
        }
    }
}
