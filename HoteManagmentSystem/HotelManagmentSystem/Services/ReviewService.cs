using System;
using System.Collections.Generic;
using HotelManagmentSystem.Model;
using HotelManagmentSystem.Repository;

namespace HotelManagmentSystem.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _repo;

        public ReviewService(IReviewRepository repo)
        {
            _repo = repo;
        }

        public void LeaveReview(int guestId, int roomId, int rating, string comment)
        {
            if (rating < 1 || rating > 5)
            {
                Console.WriteLine("Rating must be between 1 and 5.");
                return;
            }

            var review = new Review
            {
                GuestId = guestId,
                RoomId = roomId,
                Rating = rating,
                Comment = comment,
                ReviewDate = DateTime.Now
            };

            _repo.AddReview(review);
            Console.WriteLine("Review submitted.");
        }

        public List<Review> GetAllReviews() => _repo.GetAllReviews();
    }
}
