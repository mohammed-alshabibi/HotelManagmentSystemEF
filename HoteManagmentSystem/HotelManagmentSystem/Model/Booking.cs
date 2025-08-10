using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagmentSystem.Model
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        public int GuestId { get; set; }
        public Guest Guest { get; set; }

        public int RoomId { get; set; }
        public Room Room { get; set; }

        public DateTime BookingDate { get; set; }

        [Required]
        public int Night { get; set; }

        [Required]
        public double TotalCost { get; set; }
    }
}
