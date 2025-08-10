using HotelManagmentSystem.Model;

namespace HotelManagmentSystem.Repository
{
    public interface IReviewRepository
    {
        void AddReview(Review review);
        List<Review> GetAllReviews();
        Review GetReviewById(int id);
        List<Review> GetReviewsByRoomId(int roomId);
    }
}