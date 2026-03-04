using Cursus_Bussiness.Service.Interfaces;
using Cursus_Data.Models.DTOs.LessonDTO;
using Microsoft.AspNetCore.Mvc;

namespace Cursus_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnswerController : ControllerBase
    {
        private readonly ICourseService _course;

        public AnswerController(ICourseService course)
        {
            _course = course;
        }

        [HttpPost("Create-Answer")]
        public async Task<IActionResult> AddAnswer(AddAnswerDTO answerDTO, string questionId)
        {
            try
            {
                var result = await _course.AddAnswer(answerDTO, questionId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("Update-Answer-{answerId}")]
        public async Task<IActionResult> UpdateAnswer(AddAnswerDTO updateAnswerDTO, string answerId)
        {
            try
            {
                var result = await _course.UpdateAnswer(updateAnswerDTO, answerId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("Get-Answer-{questionId}")]
        [HttpGet]
        public async Task<IActionResult> GetAnswerByID(string questionId)
        {
            try
            {
                var result = await _course.GetAnswerByID(questionId);
                if (result == null)
                {
                    return NotFound(new { message = $"answer with questionId {questionId} not found!" });
                }
                return Ok(result);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("Delete-Answer-{answerId}")]
        public async Task<IActionResult> DeleteAnswer(string answerId)
        {
            try
            {
                await _course.RemoveAnswer(answerId);
                return Ok($"Successfully deleted answer with id {answerId}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

  
    }

}
