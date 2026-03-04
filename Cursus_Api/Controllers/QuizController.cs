using Cursus.Models;
using Cursus_Bussiness.Service.Interfaces;
using Cursus_Data.Models.DTOs.LessonDTO;
using Microsoft.AspNetCore.Mvc;

namespace Cursus_Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class QuizController : ControllerBase
    {
        private readonly ICourseService _course;

        public QuizController(ICourseService course)
        {
            _course = course;
        }

        [HttpPost("Create-Quiz")]
        public async Task<IActionResult> AddQuiz(AddQuizDTO quizDTO, string courseId, string lessonId)
        {
            try
            {
                var result = await _course.AddQuiz(quizDTO, courseId, lessonId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("Update-Quiz-{quizId}")]
        public async Task<IActionResult> UpdateQuiz(AddQuizDTO updateQuizDTO, string quizId)
        {
            try
            {
                var result = await _course.UpdateQuiz(updateQuizDTO, quizId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("Get-Quiz-{lessonId}")]
        [HttpGet]
        public async Task<IActionResult> GetQuizById(string lessonId)
        {
            try
            {
                var result = await _course.GetQuizByID(lessonId);
                if (result == null)
                {
                    return NotFound(new { message = $"quiz with lessonId {lessonId} not found!" });
                }
                return Ok(result);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("Delete-Quiz-{quizId}")]
        public async Task<IActionResult> DeleteQuiz(string quizId)
        {
            try
            {
                await _course.RemoveQuiz(quizId);
                return Ok($"Successfully deleted quiz with id {quizId}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}

