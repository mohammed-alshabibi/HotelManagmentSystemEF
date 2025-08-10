using System;
using System.Collections.Generic;
using HotelManagmentSystem.Model;
using HotelManagmentSystem.Repository;

namespace HotelManagmentSystem.Services
{
    public class GuestService : IGuestService
    {
        private readonly IGuestRepository _repo;

        public GuestService(IGuestRepository repo)
        {
            _repo = repo;
        }

        public void AddGuest(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Guest name cannot be empty.");
                return;
            }

            var guest = new Guest { Name = name };
            _repo.AddGuest(guest);
            Console.WriteLine("Guest added.");
        }

        public List<Guest> GetAllGuests() => _repo.GetAllGuests();

        public Guest GetGuestByName(string name) => _repo.GetGuestByName(name);
    }
}
