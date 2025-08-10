using System;
using HotelManagmentSystem.Services;
using HotelManagmentSystem.Repository;

class Program
{
    static void Main()
    {
        // Repositories
        var guestRepo = new GuestRepository();
        var roomRepo = new RoomRepository();
        var bookingRepo = new BookingRepository();
        var reviewRepo = new ReviewRepository();

        // Services
        var guestService = new GuestService(guestRepo);
        var roomService = new RoomService(roomRepo);
        var bookingService = new BookingService(bookingRepo, roomRepo);
        var reviewService = new ReviewService(reviewRepo);

        while (true)
        {
            Console.WriteLine("\n=== Hotel Management System ===");
            Console.WriteLine("1. Add Guest");
            Console.WriteLine("2. Add Room");
            Console.WriteLine("3. Make Booking");
            Console.WriteLine("4. Leave Review");
            Console.WriteLine("5. View All Bookings");
            Console.WriteLine("6. View All Reviews");
            Console.WriteLine("7. Exit");
            Console.Write("Enter your choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter guest name: ");
                    string guestName = Console.ReadLine();
                    guestService.AddGuest(guestName);
                    break;

                case "2":
                    Console.Write("Enter room number: ");
                    int roomNumber = int.Parse(Console.ReadLine());
                    Console.Write("Enter daily rate: ");
                    double rate = double.Parse(Console.ReadLine());
                    roomService.AddRoom(roomNumber, rate);
                    break;

                case "3":
                    Console.Write("Enter guest name: ");
                    string gName = Console.ReadLine();
                    var guest = guestService.GetGuestByName(gName);
                    if (guest == null)
                    {
                        Console.WriteLine("Guest not found.");
                        break;
                    }

                    Console.Write("Enter room number: ");
                    int rNum = int.Parse(Console.ReadLine());
                    var room = roomService.GetRoomByNumber(rNum);
                    if (room == null)
                    {
                        Console.WriteLine("Room not found.");
                        break;
                    }

                    Console.Write("Enter number of nights: ");
                    int nights = int.Parse(Console.ReadLine());

                    bookingService.MakeBooking(guest.GuestId, room.RoomId, nights);
                    break;

                case "4":
                    Console.Write("Enter guest name: ");
                    string guestN = Console.ReadLine();
                    var reviewer = guestService.GetGuestByName(guestN);
                    if (reviewer == null)
                    {
                        Console.WriteLine("Guest not found.");
                        break;
                    }

                    Console.Write("Enter room number: ");
                    int roomNum = int.Parse(Console.ReadLine());
                    var reviewedRoom = roomService.GetRoomByNumber(roomNum);
                    if (reviewedRoom == null)
                    {
                        Console.WriteLine("Room not found.");
                        break;
                    }

                    Console.Write("Enter rating (1-5): ");
                    int rating = int.Parse(Console.ReadLine());

                    Console.Write("Enter comment: ");
                    string comment = Console.ReadLine();

                    reviewService.LeaveReview(reviewer.GuestId, reviewedRoom.RoomId, rating, comment);
                    break;

                case "5":
                    Console.WriteLine("\n--- Bookings ---");
                    foreach (var b in bookingService.GetAllBookings())
                    {
                        Console.WriteLine($"Guest: {b.Guest.Name}, Room: {b.Room.RoomNumber}, Nights: {b.Night}, Total: {b.TotalCost}");
                    }
                    break;

                case "6":
                    Console.WriteLine("\n--- Reviews ---");
                    foreach (var r in reviewService.GetAllReviews())
                    {
                        Console.WriteLine($"Guest: {r.Guest.Name}, Room: {r.Room.RoomNumber}, Rating: {r.Rating}, Comment: {r.Comment}");
                    }
                    break;

                case "7":
                    Console.WriteLine("Goodbye!");
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }
}
