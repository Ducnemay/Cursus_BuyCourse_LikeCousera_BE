using Cursus.Models;
using Cursus_Bussiness.Service.Interfaces;
using Cursus_Data.Models.DTOs.ReviewDTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cursus_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;

        public ReviewController( IReviewService reviewService) {
            _reviewService = reviewService;
        }
        [Route("Add-Review-{accountId}-{courseId}")]
        [HttpPost]
        public async Task<IActionResult> AddReview(AddReviewDTO review, string accountId, string courseId)
        {
            try
            {
                var course = await _reviewService.AddReview(review, accountId, courseId);
                return Ok(course);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("Update-Review-{accountId}-{courseId}")]
        [HttpPut]
        public async Task<IActionResult> UpdateReview(UpdateReviewDTO review, string accountId, string courseId)
        {
            try
            {
                var reviewDTO = await _reviewService.UpdateReview(review, accountId, courseId);
                return Ok(reviewDTO);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("Get_Reviews_By_CourseID")]
        [HttpGet]
        public async Task<IActionResult> GetReviewsByCourseID(string courseID)
        {
            try
            {
                var result = await _reviewService.GetReviews(courseID);
                if (result == null)
                {
                    return NotFound(new { message = $"reviews  is empty! " });
                }
                return Ok(result);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("Get_All_Reviews")]
        [HttpGet]
        public async Task<IActionResult> GetAllReviews()
        {
            try
            {
                var result = await _reviewService.GetReviews();
                if (result == null)
                {
                    return NotFound(new { message = $"reviews  is empty! " });
                }
                return Ok(result);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("Delete-Review-{reviewId}")]
        [HttpDelete]
        public async Task<IActionResult> RemoveReview(string reviewId)
        {
            try
            {
                var review = await _reviewService.RemoveReview(reviewId);
                return Ok($"successfully Deleted review with id {reviewId}");

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
