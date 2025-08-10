using HotelManagmentSystem.Data;
using HotelManagmentSystem.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagmentSystem.Repository
{
    class GuestRepository : IGuestRepository
    {
        private readonly HotelDbContext _context;

        public GuestRepository()
        {
            _context = new HotelDbContext();
        }

        public void AddGuest(Guest guest)
        {
            _context.Guests.Add(guest);
            _context.SaveChanges();
        }

        public Guest GetGuestById(int id)
        {
            return _context.Guests.Find(id);
        }

        public Guest GetGuestByName(string name)
        {
            return _context.Guests.FirstOrDefault(g => g.Name == name);
        }

        public List<Guest> GetAllGuests()
        {
            return _context.Guests.ToList();
        }
    }
}
