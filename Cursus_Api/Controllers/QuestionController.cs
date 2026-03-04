using Cursus_Bussiness.Service.Interfaces;
using Cursus_Data.Models.DTOs.LessonDTO;
using Microsoft.AspNetCore.Mvc;

namespace Cursus_Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class QuestionController : ControllerBase
    {
        private readonly ICourseService _course;

        public QuestionController(ICourseService course)
        {
            _course = course;
        }

        [HttpPost("Create-Question")]
        public async Task<IActionResult> AddQuestion(AddQuestionDTO questionDTO, string quizId)
        {
            try
            {
                var result = await _course.AddQuestion(questionDTO, quizId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("Update-Question-{questionId}")]
        public async Task<IActionResult> UpdateQuestion(AddQuestionDTO updateQuestionDTO, string questionId)
        {
            try
            {
                var result = await _course.UpdateQuestion(updateQuestionDTO, questionId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("Get-Question-{quizId}")]
        [HttpGet]
        public async Task<IActionResult> GetQuestionByID(string quizId)
        {
            try
            {
                var result = await _course.GetQuestionsByID(quizId);
                if (result == null)
                {
                    return NotFound(new { message = $"question with quizId {quizId} not found!" });
                }
                return Ok(result);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("Delete-Question-{questionId}")]
        public async Task<IActionResult> DeleteQuestion(string questionId)
        {
            try
            {
                await _course.RemoveQuestion(questionId);
                return Ok($"Successfully deleted question with id {questionId}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }

}
