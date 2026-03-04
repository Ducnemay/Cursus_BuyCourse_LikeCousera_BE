using AutoMapper;
using Cursus.Models;
using Cursus_Bussiness.Service.Interfaces;
using Cursus_Data.Models.DTOs.ReviewDTO;
using Cursus_Data.Repositories.Implements;
using Cursus_Data.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Bussiness.Service.Implements
{
    public class ReviewService:IReviewService
    {
        private readonly IConfiguration _configuration;
        private readonly IReviewRepo _reviewRepo;
        private readonly IMapper _mapper;
        private readonly ICourseRepo _courseRepo;

        public ReviewService(IConfiguration configuration,IReviewRepo reviewRepo,IMapper mapper,ICourseRepo courseRepo)
        {
            _configuration = configuration;
            _reviewRepo = reviewRepo;
            _mapper = mapper;
            _courseRepo = courseRepo;
        }

        public async Task<ICollection<Review>> GetReviews()
        {
            try
            {
                var reviews = await _reviewRepo.GetReviews();
                return reviews;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting reviews: {ex.Message}");
                throw;
            }
        }
        public async Task<ICollection<Review>> GetReviews(string courseID)
        {
            try
            {
                var reviews = await _reviewRepo.GetReviewsById(courseID);
                return reviews;
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");

            }
        }
        public async Task<AddReviewDTO> AddReview(AddReviewDTO review, string accountId, string courseId)
        {
            try
            {
                var Addreview = new Review
                {
                    Id = "CO" + Guid.NewGuid().ToString(),
                    IsActive = true,
                    Rating = review.Rating,
                    AccountId = accountId,
                    CourseId=courseId,
                    ReviewMessage = review.ReviewMessage,
                    CreateAt = DateTime.UtcNow,
                };
                await _reviewRepo.AddReview(Addreview);
                var reviewDto = _mapper.Map<AddReviewDTO>(review);
                return reviewDto;


            }
            catch (ArgumentNullException ex)
            {
                throw new Exception($"{ex.Message}");

            }
        }
        public async Task<UpdateReviewDTO> UpdateReview(UpdateReviewDTO updateReview, string accountId, string courseId)
        {
            try
            {
                var reviews = await _courseRepo.GetByID<Review>(updateReview.Id);
                if (reviews != null)
                {
                    reviews.ReviewMessage = updateReview.ReviewMessage;
                    reviews.Rating = updateReview.Rating;
                    await _reviewRepo.Update(reviews);
                }
                var updateDto = _mapper.Map<UpdateReviewDTO>(reviews);
                return updateDto;
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }

        }

        public async Task<UpdateReviewDTO> RemoveReview(string reviewId)
        {
            try
            {
                var review = await _courseRepo.GetByID<Review>(reviewId);
                if (review != null)
                {
                    review.IsActive = false;
                    review.DeleteAt = DateTime.UtcNow;
                    await _reviewRepo.Update(review);
                    var deleteReviewDto = _mapper.Map<UpdateReviewDTO>(review);
                    return deleteReviewDto;
                }
                else
                {
                    throw new Exception("review not found");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");

            }
        }

    }
}
