using HotelManagmentSystem.Model;

namespace HotelManagmentSystem.Services
{
    public interface IReviewService
    {
        List<Review> GetAllReviews();
        void LeaveReview(int guestId, int roomId, int rating, string comment);
    }
}