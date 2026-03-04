using Cursus.DTOs.AccountDTO;
using Cursus.Models;
using Cursus_Business.Service.Interfaces;
using Cursus_Bussiness.Service.Interfaces;
using Cursus_Data.Models.DTOs.CourseDTO;
using Cursus_Data.Models.DTOs.LessonDTO;
using Cursus_Data.Models.DTOs.ReviewDTO;
using Cursus_Data.Models.Entities;
using Cursus_Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cursus_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _course;
        private readonly ICourseRepo _courseRepo;
        private readonly IFirebaseService _firebase;

        public CourseController(ICourseService course, ICourseRepo courseRepo, IFirebaseService firebase)
        {
            _course = course;
            _courseRepo = courseRepo;
            _firebase = firebase;
        }
        [Route("Create-Course")]
        [HttpPost]
        public async Task<IActionResult> AddCourse(IFormFile? poster, [FromForm] AddCourseDTO courseDTO, string accountId, string categoryId)
        {
            try
            {
                var result = await _course.AddCourse(poster, courseDTO, accountId, categoryId);
                return Ok(result);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [Route("Enrollment-{courseId}-{accountId}")]
        [HttpPost]
        public async Task<IActionResult> Enrollment(string courseId, string accountId)
        {
            try
            {
                await _course.Enrollment(courseId, accountId);
                return Ok($"account with id {accountId} has been erolled to course {courseId} successfully ");

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [Route("Update-Course-{courseId}")]
        [HttpPut]
        public async Task<IActionResult> UpdateCourse([FromForm] UpdateCourseDTO courseDTO, string courseId)
        {
            try
            {
                var result = await _course.UpdateCourse(courseDTO, courseId);

                return Ok(result);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("Update-Poster-{courseId}")]
        [HttpPut]
        public async Task<IActionResult> UpdatePoster(IFormFile poster, string courseId)
        {
            try
            {
                await _course.UpdatePoster(poster, courseId);

                return Ok("Successfully updated poster");


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Route("Enable-Course-{courseId}")]
        [HttpPut]
        public async Task<IActionResult> EnableCourse(string courseId)
        {
            try
            {
                var course = await _courseRepo.GetByID<Course>(courseId);

                if (course == null)
                {
                    return NotFound(new { message = $"Course with Id {courseId} not found!" });
                }
                if (course.IsActive == true)
                {
                    return BadRequest(new { message = $"Course with Id {courseId} has already been enabled!" });
                }
                var result = await _course.EnableCourseById(courseId);
                return Ok(new { message = $"Course with Id {courseId} has been enabled." });


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [Route("Get_All_Courses")]
        [HttpGet]
        public async Task<IActionResult> GetAllCourses()
        {
            try
            {
                var result = await _course.GetAllCourses();
                if (result == null)
                {
                    return NotFound(new { message = $"Courses is empty! " });
                }
                return Ok(result);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Route("Get_Courses-{accountID}")]
        [HttpGet]
        public async Task<IActionResult> GetCoursesOfAccount(string accountID)
        {
            try
            {
                var result = await _course.GetCoursesOfAccount(accountID);
                if (result == null)
                {
                    return NotFound(new { message = $"Courses of account is empty! " });
                }
                return Ok(result);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("Get_Course-{accountID}")]
        [HttpGet]
        public async Task<IActionResult> GetCourseOfAccount(string accountID)
        {
            try
            {
                var result = await _course.GetCourseOfAccount(accountID);
                if (result == null)
                {
                    return NotFound(new { message = $"Courses of account is empty! " });
                }
                return Ok(result);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("Get_Courses_Pending-{accountID}")]
        [HttpGet]
        public async Task<IActionResult> GetCoursePending(string accountID)
        {
            try
            {
                var result = await _course.GetCoursesPending(accountID);
                if (result == null)
                {
                    return NotFound(new { message = $"Courses of account is empty! " });
                }
                return Ok(result);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("Get-Courses")]
        [HttpGet]
        public async Task<IActionResult> GetListOfCourses()
        {
            try
            {
                var result = await _course.GetListOfCourses();
                if (result == null)
                {
                    return NotFound(new { message = $"Courses of account is empty! " });
                }
                return Ok(result);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("Get_Courses_Pending")]
        [HttpGet]
        public async Task<IActionResult> GetAllCoursePending()
        {
            try
            {
                var result = await _course.GetAllCoursesPending();
                if (result == null)
                {
                    return NotFound(new { message = $"Courses pending is empty! " });
                }
                return Ok(result);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Route("Get-Course-{courseId}")]
        [HttpGet]
        public async Task<IActionResult> GetCourseByID(string courseId)
        {
            try
            {
                var result = await _course.GetCourseByID(courseId);
                if (result == null)
                {
                    return NotFound(new { message = $"Course with Id {courseId} not found!" });
                }
                return Ok(result);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("Get-Enrollments-{courseId}")]
        [HttpGet]
        public async Task<IActionResult> GetEnrollments(string courseId)
        {
            try
            {
                var result = await _course.GetEnrollments(courseId);
                if (result == null)
                {
                    return NotFound(new { message = $"Course with Id {courseId} not found!" });
                }
                return Ok(result);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Route("Get-EnrolledCourse-{accountId}")]
        [HttpGet]
        public async Task<IActionResult> GetEnrolledCourses(string accountId)
        {
            try
            {
                var result = await _course.GetCourseEnrolled(accountId);
                if (result == null)
                {
                    return NotFound(new { message = $"Courses with account Id {accountId} not found!" });
                }
                return Ok(result);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            }
        [Route("Get-Courses-success-order")]
        [HttpGet]
        public async Task<IActionResult> GetCourseOrderSuccess(string accountId)
        {
            try
            {
                var result = await _course.GetCourseOrderSuccess(accountId);
                if (result == null)
                {
                    return NotFound(new { message = "not found!" });
                }
                return Ok(result);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

            [Route("Check-Purchased")]
            [HttpGet]
            public async Task<IActionResult> CheckPurchased(string accountId, string courseId)
            {
                try
                {
                    var isPurchased = await _course.GetIdCourseOrderSuccess(accountId, courseId);
                    return Ok(new { isPurchased });
                }
                catch (Exception ex)
                {
                    return BadRequest(new { message = ex.Message });
                }
            }


        [Route("Get-StudentInfo-{accountId}-{courseId}")]
        [HttpGet]
        public async Task<IActionResult> GetStudentInfo(string accountId,string courseId)
        {
            try
            {
                var result = await _course.GetStudentInfo(accountId,courseId);
                if (result == null)
                {
                    return NotFound(new { message = "not found!" });
                }
                return Ok(result);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Route("Get-StudentList-{courseId}")]
        [HttpGet]
        public async Task<IActionResult> GetStudentList(string courseId)
        {
            try
            {
                var result = await _course.GetStudentList( courseId);
                if (result == null)
                {
                    return NotFound(new { message = "not found!" });
                }
                return Ok(result);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Route("Reject_Course-{courseId}")]
        [HttpDelete]
        public async Task<IActionResult> RemoveCourse(string courseId)
        {
            try
            {
                var course = await _courseRepo.GetByID<Course>(courseId);

                if (course == null)
                {
                    return NotFound(new { message = $"Course with Id {courseId} not found!" });
                }
                if (course.IsActive == false)
                {
                    return BadRequest(new { message = $"Course with Id {courseId} has already been removed!" });
                }
                var result = await _course.RemoveCourseById(courseId);

                return Ok(new { message = $"Course with Id {courseId} has been deleted." });


            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error removing course with Id {courseId}: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [Route("/accept-course")]
        [HttpPatch]
        public async Task<IActionResult> AcceptCourse(CourseAcceptDTO courseAcceptDTO)
        {
            return (IActionResult)await _course.acceptCourse(courseAcceptDTO);
        }

        [Route("/reject-course")]
        [HttpPatch]
        public async Task<IActionResult> RejectCourse(CourseRejectDTO courseRejectDTO)
        {
            return (IActionResult)await _course.rejectCourse(courseRejectDTO);
        }

        [Route("Reject-Course-{email}")]
        [HttpDelete]
        public async Task<IActionResult> RejectCourse(string email, MessageDTO message)
        {
            try
            {
                await _course.RejectCourse(email, "Reject Course", message);
                return Ok($" Your Reject have been sent!");


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        [Route("Get_Courses_ByCategory-{categoryId}")]
        [HttpGet]
        public async Task<IActionResult> GetCourseByCategory(string categoryId)
        {
            try
            {
                var result = await _course.GetCoursesByCategory(categoryId);
                if (result == null)
                {
                    return NotFound(new { message = $"Courses of category is empty! " });
                }
                return Ok(result);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("Get-Course-ByName")]
        [HttpPost]
        public async Task<IActionResult> Getcoursebyname(string name)
        {
            try
            {
                var course = await _course.GetCourseByName(name);
                return Ok(course);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
