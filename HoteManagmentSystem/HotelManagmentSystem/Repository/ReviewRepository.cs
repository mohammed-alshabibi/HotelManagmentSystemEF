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
    class ReviewRepository : IReviewRepository
    {
        private readonly HotelDbContext _context;

        public ReviewRepository()
        {
            _context = new HotelDbContext();
        }

        public void AddReview(Review review)
        {
            _context.Reviews.Add(review);
            _context.SaveChanges();
        }

        public Review GetReviewById(int id)
        {
            return _context.Reviews
                .Include(r => r.Guest)
                .Include(r => r.Room)
                .FirstOrDefault(r => r.ReviewId == id);
        }

        public List<Review> GetAllReviews()
        {
            return _context.Reviews
                .Include(r => r.Guest)
                .Include(r => r.Room)
                .ToList();
        }

        public List<Review> GetReviewsByRoomId(int roomId)
        {
            return _context.Reviews
                .Where(r => r.RoomId == roomId)
                .Include(r => r.Guest)
                .Include(r => r.Room)
                .ToList();
        }
    }
}
