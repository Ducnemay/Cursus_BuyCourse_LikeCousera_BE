using Cursus.Models;
using Cursus_Api.Context;
using Cursus_Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Repositories.Implements
{
    public class ReviewRepo:IReviewRepo
    {
        private readonly ApplicationDbContext _context;

        public ReviewRepo(ApplicationDbContext context) {
           _context = context;
        }
        public async Task AddReview(Review review)
        {

            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Review>> GetReviews()
        {
            return await _context.Reviews.ToListAsync();
        }

        public async Task<List<Review>> GetReviewsById(string courseID)
        {
            return await _context.Reviews.Where(c => c.CourseId == courseID).ToListAsync();
        }
        public async Task Update<T>(T entity) where T : class
        {
            _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}
