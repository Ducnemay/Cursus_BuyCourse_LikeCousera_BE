using Cursus.Models;
using Cursus_Bussiness.Service.Interfaces;
using Cursus_Data.Models.DTOs.LessonDTO;
using Microsoft.AspNetCore.Mvc;

namespace Cursus_Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class LessonController : Controller
    {
        private readonly ICourseService _course;

        public LessonController(ICourseService courseService)
        {
            _course = courseService;
        }
        [Route("Create-Lesson")]
        [HttpPost]
        public async Task<IActionResult> AddLesson(IFormFile video, IFormFile file, [FromForm] AddLessonDTO lessonDTO, string courseId)
        {
            try
            {
                var result = await _course.AddLesson(video, file, lessonDTO, courseId);

                return Ok(result);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("Update-Lesson-{lessonId}")]
        [HttpPut]
        public async Task<IActionResult> UpdateLesson(AddLessonDTO updateLessonDTO, string lessonId)
        {
            try
            {
                var result = await _course.UpdateLesson(updateLessonDTO, lessonId);

                return Ok(result);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("Get-Lesson-{courseId}")]
        [HttpGet]
        public async Task<IActionResult> GetLessonByID(string courseId)
        {
            try
            {
                var lesson = await _course.GetLessonByID(courseId);

                if (lesson == null)
                {
                    return NotFound(new { message = $"Lesson with Id {courseId} not found!" });
                }



                return Ok(lesson);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return BadRequest("An error occurred while fetching lesson and quiz.");
            }
        }
        [Route("Delete-Lesson-{lessonId}")]
        [HttpDelete]
        public async Task<IActionResult> DeleteLesson(string lessonId)
        {
            try
            {
                await _course.RemoveLesson(lessonId);
                return Ok($"successfully Deleted lesson with id {lessonId}");

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
