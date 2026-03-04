using Cursus.DTOs.AccountDTO;
using Cursus.Models;
using Cursus_Data.Models.DTOs.CourseDTO;
using Cursus_Data.Models.DTOs.LessonDTO;
using Cursus_Data.Models.DTOs.ReviewDTO;
using Cursus_Data.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Bussiness.Service.Interfaces
{
    public interface ICourseService
    {
        Task<AddCourseDTO> AddCourse( IFormFile? poster,AddCourseDTO courseDTO, string accountId, string categoryId);
        Task<UpdateCourseDTO> UpdateCourse( UpdateCourseDTO updateCourse, string courseId);
        Task UpdatePoster(IFormFile poster,string courseId);
        Task<RemoveCourseDTO> RemoveCourseById(string courseId);
        Task<RemoveCourseDTO> EnableCourseById(string courseId);
        Task<GetCourseDTO> GetCourseByID(string courseId);
        Task<ICollection<GetCourseDTO>> GetCoursesOfAccount(string accountID);
        Task<ICollection<GetCourseDTO>> GetCourseOfAccount(string accountID);
        Task<ICollection<GetCourseDTO>> GetCoursesPending(string accountID);
        Task<ICollection<GetCourseDTO>> GetAllCoursesPending();
        Task<ICollection<GetCourseDTO>> GetListOfCourses();
        Task<ICollection<GetCourseDTO>> GetAllCourses();
        Task<ICollection<Course>> GetCourseByName(string name);
        Task<AddLessonDTO> AddLesson(IFormFile video, IFormFile file, AddLessonDTO lesson, string courseId);
        Task<ICollection<Lesson>> GetLessonByID(string courseId);
        Task<AddQuestionDTO> AddQuestion(AddQuestionDTO question, string quizId);
        Task<AddQuizDTO> AddQuiz(AddQuizDTO quiz, string courseId, string lessonId);
        Task<ICollection<Question>> GetQuestionsByID(string quizId);
        Task<AddAnswerDTO> AddAnswer(AddAnswerDTO answer, string questionId);
        Task<ICollection<Answer>> GetAnswerByID(string questionId);
        Task<ICollection<Quiz>> GetQuizByID(string lessonId);
        Task<AddQuizDTO> UpdateQuiz( AddQuizDTO quizDTO,string quizId);
        Task<AddLessonDTO> UpdateLesson(AddLessonDTO lessonDTO, string lesonId);
        Task<AddAnswerDTO> UpdateAnswer(AddAnswerDTO answerDTO, string answerId);
        Task<AddQuestionDTO> UpdateQuestion(AddQuestionDTO questionDTO, string questionId);
        Task RemoveQuiz(string quizId);
        Task RemoveLesson(string lessonId);
        Task RemoveQuestion(string questionId);
        Task RemoveAnswer(string answerId);
        Task Enrollment(string  courseId, string accountId);
        Task<Course> acceptCourse(CourseAcceptDTO courseAcceptDTO);
        Task<Course> rejectCourse(CourseRejectDTO courseRejectDTO);
        Task<ICollection<CourseOfAccoutDTO>> GetEnrollments(string courseId);
        Task<ICollection<CourseOfAccoutDTO>> GetCourseEnrolled(string accountId);

        Task<ICollection<GetCourseLessonDTO>> GetCourseOrderSuccess(string accountId);
        Task<bool> GetIdCourseOrderSuccess(string accountId,string courseId);
        Task RejectCourse(string toEmail, string subject, MessageDTO message);
        Task<CourseOfAccount> GetStudentInfo (string accountId,string courseId);
        Task<ICollection<CourseOfAccount>> GetStudentList( string courseId);
        Task<ICollection<GetCourseDTO>> GetCoursesByCategory(string categoryId);




    }
}
