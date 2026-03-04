using Cursus.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Repositories.Interfaces
{
    public interface IReviewRepo
    {
        Task AddReview(Review review);
        Task<List<Review>> GetReviews();
        Task<List<Review>> GetReviewsById(string courseID);
        Task Update<T>(T entity) where T : class;

    }
}
