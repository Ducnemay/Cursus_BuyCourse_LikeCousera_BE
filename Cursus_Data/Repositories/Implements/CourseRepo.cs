using AutoMapper;
using Cursus.Models;
using Cursus_Api.Context;
using Cursus_Data.Models.DTOs.CourseDTO;
using Cursus_Data.Models.Entities;
using Cursus_Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Repositories.Implements
{
    public class CourseRepo : ICourseRepo
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public CourseRepo(ApplicationDbContext context, IConfiguration configuration, IMapper mapper)
        {
            _context = context;
            _configuration = configuration;
            _mapper = mapper;
        }
        public async Task AddCourseAsync(Course course)
        {
            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Course>> GetAllCourses(string accountID)
        {
            return await _context.Courses.Where(c => c.AccountId == accountID && c.IsActive == true).ToListAsync();
        }
        public async Task<List<Course>> GetAllCourse(string accountID)
        {
            return await _context.Courses.Where(c => c.AccountId == accountID ).ToListAsync();
        }
        public async Task<List<Course>> GetCoursesPending(string accountID)
        {
            return await _context.Courses.Where(c => c.AccountId == accountID && c.IsActive == false).ToListAsync();
        }

        public async Task UpdateCourse(Course course)
        {
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Course>> GetAllCourses()
        {
            return await _context.Courses
                        .Include(c => c.Account)
                        .Include(c => c.Category).Where(c => c.IsActive == true)
                        .ToListAsync();

        }

        public async Task AddQuiz(Quiz quiz)
        {
            await _context.AddAsync(quiz);
            await _context.SaveChangesAsync();
        }

        public async Task AddLesson(Lesson lesson)
        {
            await _context.Lessons.AddAsync(lesson);
            await _context.SaveChangesAsync();
        }

        public async Task AddQuestion(Question question)
        {
            await _context.Questions.AddAsync(question);
            await _context.SaveChangesAsync();

        }

        public async Task<List<Lesson>> GetLessons(string courseID)
        {
            return await _context.Lessons.Where(c => c.CourseId == courseID).ToListAsync();
        }



        public async Task<List<Question>> GetQuestionsByID(string quizID)
        {
            return await _context.Questions.Where(q => q.QuizId == quizID).ToListAsync();
        }

        public async Task AddAnswer(Answer answer)
        {
            await _context.Answers.AddAsync(answer);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Answer>> GetAnswerByID(string questionID)
        {
            return await _context.Answers.Where(q => q.QuestionId == questionID).ToListAsync();
        }
        public async Task<List<Quiz>> GetQuizById(string lessonID)
        {
            return await _context.Quizzes.Where(l => l.LessonId == lessonID).ToListAsync();
        }


        public async Task<T> GetByID<T>(string id) where T : class
        {
            return await _context.Set<T>().FindAsync(id);
        }
        public async Task Update<T>(T entity) where T : class
        {
            _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task Enroll(CourseOfAccount courseOfAccount)

        {
            await _context.AddAsync(courseOfAccount);
            await _context.SaveChangesAsync();
        }

        public async Task<List<CourseOfAccount>> GetEnrollments(string courseId)
        {
            return await _context.CourseOfAccounts.Where(co => co.CourseId == courseId).ToListAsync();
        }

        public async Task<List<Course>> GetAllCoursesPending()
        {
            return await _context.Courses.Where(c => c.IsActive == false).ToListAsync();
        }
        public async Task<List<Course>> GetCourseList()
        {
            return await _context.Courses.ToListAsync();
        }


        public async Task<Course> GetCourseById(string id)
        {
            return await _context.Courses
                        .Include(c => c.Account)
                        .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Course>> GetCoursesByOrderId(string orderId)
        {
            try
            {
                var courses = await _context.Orders
                    .Where(o => o.OrderId == orderId && o.Status == true) // Lọc các đơn hàng có trạng thái thanh toán thành công
                    .SelectMany(o => o.OrderDetails)
                    .Select(od => od.Course)
                    .ToListAsync();

                return courses;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving courses by order ID", ex);
            }
        }

        public async Task<List<Lesson>> GetLessonsByCourseId(string courseId)
        {
            try
            {
                var lessons = await _context.Courses
                    .Where(c => c.Id == courseId)
                    .SelectMany(c => c.Lessons)
                    .ToListAsync();

                return lessons;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving lessons by course ID", ex);
            }
        }
        public async Task<Quiz> GetQuizByQuizId(string id)
        {
            return await _context.Quizzes.FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<Question> GetQuestionByQuestionId(string id)
        {
            return await _context.Questions.FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<Answer> GetAnswerByAnswerId(string id)
        {
            return await _context.Answers.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Course>> GetCourseByname(string name)
        {
            return await _context.Courses.Where(x => x.CourseName.Contains(name) && x.IsActive == true).ToListAsync();
        }
        public async Task<CourseOfAccount> GetstudentAccount(string accountId, string courseId)
        {
            return await _context.CourseOfAccounts.FirstOrDefaultAsync(ca => ca.AccountId == accountId && ca.CourseId == courseId);
        }

        public async Task<List<CourseOfAccount>> GetStudentList(string courseId)
        {
            return await _context.CourseOfAccounts.Where(ca => ca.CourseId == courseId).ToListAsync();
        }

        public async Task<List<CourseOfAccount>> GetEnrollmentIsactive(string courseId)
        {
            return await _context.CourseOfAccounts.Where(co => co.CourseId == courseId && co.IsActive).ToListAsync();
        }

        public async Task<CourseOfAccount> GetEnrollmentByCourseAndAccount(string courseId, string accountId)
        {
            return await _context.CourseOfAccounts
                .FirstOrDefaultAsync(co => co.CourseId == courseId && co.AccountId == accountId && co.IsActive);
        }

        public Task<CourseOfAccount> GetStudentInfo(string accountId, string courseId)
        {
            throw new NotImplementedException();
        }

        public async Task<List<CourseOfAccount>> GetCourseEnrolled(string accountId)
        {
            return await _context.CourseOfAccounts.Where(co => co.AccountId == accountId && co.IsActive==true).ToListAsync();
        }
        public async Task<List<Course>> GetCoursesByCategory(string categoryId)
        {
            return await _context.Courses.Where(c => c.CategoryId == categoryId && c.IsActive==true).ToListAsync();

        }
    }
}
