using Cursus.Models;
using Cursus_Data.Models.DTOs.ReviewDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Bussiness.Service.Interfaces
{
    public interface IReviewService
    {
        Task<ICollection<Review>> GetReviews();
        Task<ICollection<Review>> GetReviews(string courseID);
        Task<AddReviewDTO> AddReview(AddReviewDTO review, string accountId, string courseId);
        Task<UpdateReviewDTO> UpdateReview(UpdateReviewDTO updateReview, string accountId, string courseId);
        Task<UpdateReviewDTO> RemoveReview(string reviewId);
    }
}
