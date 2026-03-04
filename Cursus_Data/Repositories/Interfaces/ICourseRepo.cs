using Cursus.Models;
using Cursus_Data.Models.DTOs.CourseDTO;
using Cursus_Data.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Repositories.Interfaces
{
    public interface ICourseRepo
    {
        Task AddCourseAsync(Course course);
        Task UpdateCourse(Course course);
        Task<List<Course>> GetAllCourses(string accoutID);
        Task<List<Course>> GetAllCourse(string accoutID);

        Task<List<Lesson>> GetLessons(string courseID);
        Task<List<Course>> GetCoursesPending(string accountID);
        Task<List<Course>> GetAllCoursesPending();
        Task <Course> GetCourseById(string id);
        Task<List<Course>> GetCourseByname(string name);

        Task<List<Course>> GetAllCourses();
        Task AddQuiz(Quiz quiz);
        Task AddLesson(Lesson lesson);
        Task AddAnswer(Answer answer);
        Task AddQuestion(Question question);
        Task<List<Question>> GetQuestionsByID(string quizID);
        Task<List<Answer>> GetAnswerByID(string questionID);
        Task<List<Quiz>> GetQuizById(string lessonID);
        Task<CourseOfAccount> GetStudentInfo(string accountId, string courseId);
        Task<CourseOfAccount> GetstudentAccount(string accountId, string courseId);
        Task<T> GetByID<T>(string id) where T : class;
        Task Update<T>(T entity) where T : class;
        Task Enroll(CourseOfAccount courseOfAccount);
        Task<List<CourseOfAccount>> GetEnrollments(string courseId);
        Task<List<CourseOfAccount>> GetCourseEnrolled(string accountId);

        Task<List<CourseOfAccount>> GetEnrollmentIsactive(string courseId);
        Task<CourseOfAccount> GetEnrollmentByCourseAndAccount(string courseId, string accountId);
        Task<List<CourseOfAccount>> GetStudentList(string courseId);
        Task<List<Course>> GetCoursesByOrderId(string orderId);
        Task<List<Lesson>> GetLessonsByCourseId(string courseId);
        Task<Quiz> GetQuizByQuizId(string id);
        Task<Question> GetQuestionByQuestionId(string id);
        Task<Answer> GetAnswerByAnswerId(string id);
         Task<List<Course>> GetCourseList();
        Task<List<Course>> GetCoursesByCategory(string categoryId);

    }
}
