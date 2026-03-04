using AutoMapper;
using Cursus.Models;
using Cursus.Repositories.Interfaces;
using Cursus_Api.Context;
using Cursus_Business.Common;
using Cursus_Business.Service.Interfaces;
using Cursus_Bussiness.Service.Interfaces;
using Cursus_Data.Models.DTOs.CourseDTO;
using Cursus_Data.Models.DTOs.LessonDTO;
using Cursus_Data.Models.DTOs.ReviewDTO;
using Cursus_Data.Models.Entities;
using Cursus_Data.Repositories.Implements;
using Cursus_Data.Repositories.Interfaces;
using Google.Cloud.Storage.V1;
using MailKit.Search;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using System.Diagnostics.CodeAnalysis;
using System.Formats.Asn1;
using System.IO;
using Cursus_Api;

using System.Linq.Expressions;
using Cursus_Data.Models.DTOs;



namespace Cursus_Bussiness.Service.Implements
{
    public class CourseService : ICourseService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ICourseRepo _courseRepo;
        private readonly ICategoriesRepo _categoryRepo;
        private readonly IAccountRepo _accountRepo;
        private readonly IOrderRepo _orderRepo;
        private readonly IMapper _mapper;
        private readonly IFirebaseService _firebase;
        private readonly IEmailService _email;
        private readonly IPaymentRepo _paymentRepo;

        public CourseService(ApplicationDbContext context, IConfiguration configuration, IPaymentRepo paymentRepo, ICourseRepo courseRepo, ICategoriesRepo categoryRepo, IAccountRepo accountRepo, IOrderRepo orderRepo, IMapper mapper, IFirebaseService firebase, IEmailService email)
        {
            _context = context;
            _configuration = configuration;
            _courseRepo = courseRepo;
            _categoryRepo = categoryRepo;
            _accountRepo = accountRepo;
            _orderRepo = orderRepo;
            _mapper = mapper;
            _firebase = firebase;
            _email = email;
            _paymentRepo = paymentRepo;
        }

        public async Task<AddCourseDTO> AddCourse(IFormFile? poster, AddCourseDTO courseDTO, string accountId, string categoryId)
        {
            try
            {
                if (courseDTO == null)
                {
                    throw new ArgumentNullException(nameof(courseDTO), "AddCourseDTO cannot be null");
                }

                var account = await _courseRepo.GetByID<Account>(accountId);
                var category = await _courseRepo.GetByID<Course>(categoryId);

                if (account == null)
                {
                    throw new ArgumentNullException("Account not found");
                }

                if (account.RoleId == "2")
                {
                    string? path = await _firebase.UploadImage(poster, "images", accountId);
                    string? path2 = await _firebase.GetImagePath(path, "images");
                    var course = new Course
                    {
                        Id = "CO" + Guid.NewGuid().ToString().Substring(0, 5),
                        AccountId = accountId,
                        CategoryId = categoryId,
                        IsActive = false,
                        CreateAt = DateTime.UtcNow,
                        Pricing = courseDTO.Pricing,
                        CourseName = courseDTO.CourseName,
                        CourseDescription = courseDTO.CourseDescription,
                        Poster = path2,

                    };

                    await _courseRepo.AddCourseAsync(course);

                    var addedCourseDto = _mapper.Map<AddCourseDTO>(course);
                    return addedCourseDto;
                }
                else
                {
                    throw new UnauthorizedAccessException("Account does not have the required role to create a course.");
                }
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"ArgumentNullException: {ex.Message}");
                throw;
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"UnauthorizedAccessException: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding course: {ex.Message}");
                throw new Exception("Failed to add course", ex);
            }
        }

        public async Task<RemoveCourseDTO> EnableCourseById(string courseId)
        {
            try
            {

                var courseEnable = await _courseRepo.GetByID<Course>(courseId);
                if (courseEnable == null)
                {
                    throw new KeyNotFoundException($"Course with ID: {courseId} not found.");
                }
                courseEnable.IsActive = true;
                courseEnable.UpdateAt = DateTime.UtcNow;
                await _courseRepo.UpdateCourse(courseEnable);
                var enable = _mapper.Map<RemoveCourseDTO>(courseEnable);
                return enable;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error enabling course: {ex.Message}");
                throw;
            }
        }

        public async Task<GetCourseDTO> GetCourseByID(string courseId)
        {
            try
            {
                var course = await _courseRepo.GetCourseById(courseId);
                if (course == null)
                {
                    throw new KeyNotFoundException($"Course with ID: {courseId} not found.");
                }
                var courseDto = _mapper.Map<GetCourseDTO>(course);

                return courseDto;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex.Message}");
                throw;
            }
        }

        public async Task<ICollection<GetCourseDTO>> GetCoursesOfAccount(string accountID)
        {
            try
            {
                var courses = await _courseRepo.GetAllCourses(accountID);
                var account = await _courseRepo.GetByID<Account>(accountID);
                if (account == null)
                {
                    throw new KeyNotFoundException($"accountID ${accountID} not found");
                }

                var courseDTOs = _mapper.Map<List<GetCourseDTO>>(courses);


                return courseDTOs;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error get course of account: {ex.Message}");
                throw;
            }
        }
        public async Task<ICollection<GetCourseDTO>> GetCourseOfAccount(string accountID)
        {
            try
            {
                var courses = await _courseRepo.GetAllCourse(accountID);
                var account = await _courseRepo.GetByID<Account>(accountID);
                if (account == null)
                {
                    throw new KeyNotFoundException($"accountID ${accountID} not found");
                }

                var courseDTOs = _mapper.Map<List<GetCourseDTO>>(courses);


                return courseDTOs;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error get course of account: {ex.Message}");
                throw;
            }
        }
        public async Task<ICollection<GetCourseDTO>> GetCoursesPending(string accountID)
        {
            try
            {
                var courses = await _courseRepo.GetCoursesPending(accountID);
                var account = await _courseRepo.GetByID<Account>(accountID);
                if (account == null)
                {
                    throw new KeyNotFoundException($"accountID ${accountID} not found");
                }
                var courseDTOs = _mapper.Map<List<GetCourseDTO>>(courses);


                return courseDTOs;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error get course of account: {ex.Message}");
                throw;
            }
        }

        public async Task<RemoveCourseDTO> RemoveCourseById(string courseId)
        {
            try
            {
                var courseDeleted = await _courseRepo.GetByID<Course>(courseId);
                if (courseDeleted == null)
                {
                    throw new KeyNotFoundException($"Course with ID: {courseId} not found.");
                }
                courseDeleted.IsActive = false;
                courseDeleted.DeleteAt = DateTime.UtcNow;
                await _courseRepo.UpdateCourse(courseDeleted);

                var removeCourse = _mapper.Map<RemoveCourseDTO>(courseDeleted);
                await _context.SaveChangesAsync();
                return removeCourse;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting course: {ex.Message}");
                throw;
            }
        }


        public async Task<UpdateCourseDTO> UpdateCourse(UpdateCourseDTO updateCourse, string courseId)
        {
            try
            {
                var course = await _courseRepo.GetByID<Course>(courseId);

                if (course == null)
                {
                    throw new ArgumentException($"Course with Id {courseId} not found.");
                }

                course.CourseName = updateCourse.CourseName;
                course.Pricing = updateCourse.Pricing;
                course.CourseDescription = updateCourse.CourseDescription;
                course.UpdateAt = DateTime.UtcNow;

                await _courseRepo.UpdateCourse(course);

                // Map the updated course entity to UpdateCourseDTO
                var updatedCourseDto = _mapper.Map<UpdateCourseDTO>(course);

                return updatedCourseDto;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating course: {ex.Message}");
                throw;
            }
        }

        public async Task<ICollection<GetCourseDTO>> GetAllCourses()
        {
            try

            {
                var courses = await _courseRepo.GetAllCourses();

                var courseDTOs = _mapper.Map<ICollection<GetCourseDTO>>(courses);

                return courseDTOs;
            }
            catch (Exception ex)
            {

                throw new Exception($"An error occurred while getting courses: {ex.Message}", ex);
            }
        }

        public async Task<AddLessonDTO> AddLesson(IFormFile video, IFormFile file, AddLessonDTO lesson, string courseId)
        {
            try
            {
                var courseID = await _courseRepo.GetByID<Course>(courseId);
                var videoPath = await _firebase.UploadImage(video, "video", courseId);
                var getVideoPath = await _firebase.GetImagePath(videoPath, "video");
                var filePath = await _firebase.UploadImage(file, "file", courseId);
                var getfilePath = await _firebase.GetImagePath(filePath, "file");

                if (courseID != null)
                {
                    var Lesson = new Lesson()
                    {
                        Id = "L" + Guid.NewGuid().ToString(),
                        CourseId = courseId,
                        Video = getVideoPath,
                        file = getfilePath,
                        LessonName = lesson.LessonName,
                        IsActive = true,
                        CreateAt = DateTime.UtcNow
                    };
                    await _courseRepo.AddLesson(Lesson);
                    var addLessonDto = _mapper.Map<AddLessonDTO>(lesson);
                    return addLessonDto;

                }
                else
                {
                    throw new KeyNotFoundException($"courseID:{courseId} not found");

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding lesson: {ex.Message}");
                throw;
            }
        }

        public async Task<ICollection<Lesson>> GetLessonByID(string courseId)
        {
            try
            {
                var lessons = await _courseRepo.GetLessons(courseId);

                if (lessons != null)
                {

                    return lessons;
                }
                else
                {
                    throw new KeyNotFoundException("courseId not found");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw ex;
            }
        }

        public async Task<AddQuestionDTO> AddQuestion(AddQuestionDTO question, string quizId)
        {
            try
            {
                var quizID = await _courseRepo.GetByID<Quiz>(quizId);
                if (quizID != null)
                {
                    var Question = new Question()
                    {
                        Id = "Q" + Guid.NewGuid().ToString().Substring(0, 5),
                        QuizId = quizId,
                        QuestionName = question.QuestionName,
                        IsActive = true,
                        CreateAt = DateTime.Now,

                    };
                    await _courseRepo.AddQuestion(Question);
                    var questionDto = _mapper.Map<AddQuestionDTO>(question);
                    return questionDto;
                }
                else
                {
                    throw new KeyNotFoundException($"QuizID: {quizId} not found");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding question: {ex.Message}");
                throw;
            }
        }

        public async Task<AddQuizDTO> AddQuiz(AddQuizDTO quiz, string courseId, string lessonId)
        {
            try
            {
                var courseID = await _courseRepo.GetByID<Course>(courseId);
                var lessonID = await _courseRepo.GetByID<Lesson>(lessonId);
                if (courseID != null && lessonID != null)
                {
                    var Quiz = new Quiz()
                    {
                        Id = "Q" + Guid.NewGuid().ToString().Substring(0, 5),
                        QuizzName = quiz.QuizzName,
                        CourseId = courseId,
                        LessonId = lessonId,
                        IsActive = true,
                        CreateAt = DateTime.Now,

                    };
                    await _courseRepo.AddQuiz(Quiz);
                    var quizDTO = _mapper.Map<AddQuizDTO>(quiz);
                    return quizDTO;
                }
                else
                {
                    throw new KeyNotFoundException($"LessonID: {lessonID} and courseID:{courseID} not found");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding quiz: {ex.Message}");
                throw;
            }
        }

        public async Task<ICollection<Question>> GetQuestionsByID(string quizId)
        {
            try
            {
                var questions = await _courseRepo.GetQuestionsByID(quizId);

                var quizExists = await _courseRepo.GetByID<Quiz>(quizId);
                if (quizExists != null)
                {

                    foreach (var question in questions)
                    {
                        question.Quiz = null;
                    }
                    return questions;

                }
                else
                {
                    throw new KeyNotFoundException($"Quiz with ID: {quizId} not found");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting questions: {ex.Message}");
                throw;
            }
        }


        public async Task<AddAnswerDTO> AddAnswer(AddAnswerDTO answer, string questionId)
        {
            try
            {
                var question = await _courseRepo.GetByID<Question>(questionId);
                if (question != null)
                {
                    var Answer = new Answer()
                    {
                        Id = "AS" + Guid.NewGuid().ToString().Substring(0, 5),
                        QuestionId = questionId,
                        AnswerName = answer.AnswerName,
                        True_False = answer.True_False,
                        IsActive = true,
                        CreateAt = DateTime.Now,
                    };
                    await _courseRepo.AddAnswer(Answer);
                    var answerDTO = _mapper.Map<AddAnswerDTO>(answer);
                    return answerDTO;
                }
                else { throw new KeyNotFoundException($"No question found for questionId: {questionId}"); }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding answer: {ex.Message}");
                throw;
            }
        }

        public async Task<ICollection<Answer>> GetAnswerByID(string questionId)
        {
            try
            {
                var answer = await _courseRepo.GetAnswerByID(questionId);
                var question = await _courseRepo.GetByID<Question>(questionId);
                if (question != null)
                {
                    return answer;
                }
                else
                {
                    throw new KeyNotFoundException($"No answer found for questionId: {questionId}");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting answer: {ex.Message}");
                throw;
            }
        }

        public async Task<ICollection<Quiz>> GetQuizByID(string lessonId)
        {

            try
            {
                var quizzes = await _courseRepo.GetQuizById(lessonId);
                var lesson = await _courseRepo.GetByID<Lesson>(lessonId);

                if (lesson != null)
                {
                    return quizzes;
                }
                else
                {
                    throw new KeyNotFoundException($"No quizzes found for lessonId: {lessonId}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while getting quizzes: {ex.Message}", ex);
            }
        }

        public async Task<AddQuizDTO> UpdateQuiz(AddQuizDTO updateQuiz, string quizId)
        {
            if (updateQuiz == null)
            {
                throw new ArgumentNullException(nameof(updateQuiz), "UpdateQuiz data cannot be null.");
            }
            if (string.IsNullOrWhiteSpace(quizId))
            {
                throw new ArgumentNullException(nameof(quizId), "Quiz ID cannot be null or empty.");
            }
            var quiz = await _courseRepo.GetByID<Quiz>(quizId);

            if (quiz == null)
            {
                throw new KeyNotFoundException($"Update quiz with ID {quizId} not found.");
            }
            quiz.QuizzName = updateQuiz.QuizzName;
            await _courseRepo.Update(quiz);
            var updatedQuizDto = _mapper.Map<AddQuizDTO>(quiz);
            return updatedQuizDto;

        }


        public async Task<AddLessonDTO> UpdateLesson(AddLessonDTO lessonDTO, string lesonId)
        {
            try
            {

                var lesson = await _courseRepo.GetByID<Lesson>(lesonId);
                if (lesson != null)
                {
                    lesson.LessonName = lessonDTO.LessonName;
                    await _courseRepo.Update(lesson);
                    var updateLesson = _mapper.Map<AddLessonDTO>(lesson);
                    return updateLesson;
                }
                else
                {
                    throw new KeyNotFoundException($"Update lesson by {lesonId} not found");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }

        }

        public async Task<AddAnswerDTO> UpdateAnswer(AddAnswerDTO answerDTO, string answerId)
        {
            try
            {

                var answer = await _courseRepo.GetByID<Answer>(answerId);
                if (answer != null)
                {
                    answer.AnswerName = answer.AnswerName;
                    await _courseRepo.Update(answer);
                    var updateAnswer = _mapper.Map<AddAnswerDTO>(answer);
                    return updateAnswer;
                }
                else
                {
                    throw new KeyNotFoundException($"update review by answerID:{answerId} not found");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }
        }
        public async Task<AddQuestionDTO> UpdateQuestion(AddQuestionDTO questionDTO, string questionId)
        {
            try
            {

                var question = await _courseRepo.GetByID<Question>(questionId);
                if (question != null)
                {
                    question.QuestionName = question.QuestionName;
                    await _courseRepo.Update(question);
                    var updateQuestion = _mapper.Map<AddQuestionDTO>(question);
                    return updateQuestion;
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

        public async Task RemoveQuiz(string quizId)
        {
            try
            {
                var quiz = await _courseRepo.GetByID<Quiz>(quizId);
                if (quiz != null)
                {
                    quiz.IsActive = false;
                    quiz.DeleteAt = DateTime.UtcNow;

                }
                else
                {
                    throw new KeyNotFoundException("quizId not found");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");

            }

        }

        public async Task RemoveLesson(string lessonId)
        {
            try
            {
                var leson = await _courseRepo.GetByID<Lesson>(lessonId);
                if (leson != null)
                {
                    leson.IsActive = false;
                    leson.DeleteAt = DateTime.UtcNow;

                }
                else
                {
                    throw new KeyNotFoundException("lesson not found");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");

            }
        }

        public async Task RemoveQuestion(string questionId)
        {
            try
            {
                var question = await _courseRepo.GetByID<Question>(questionId);
                if (question != null)
                {
                    question.IsActive = false;
                    question.DeleteAt = DateTime.UtcNow;

                }
                else
                {
                    throw new KeyNotFoundException("question not found");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");

            }
        }

        public async Task RemoveAnswer(string answerId)
        {
            try
            {
                var answer = await _courseRepo.GetByID<Answer>(answerId);
                if (answer != null)
                {
                    answer.IsActive = false;
                    answer.DeleteAt = DateTime.UtcNow;

                }
                else
                {
                    throw new KeyNotFoundException("answer not found");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }
        }

        public async Task Enrollment(string courseId, string accountId)
        {
            try
            {
                var course = await _courseRepo.GetByID<Course>(courseId);
                if (course != null)
                {
                    if (course.IsActive == true)
                    {
                        // Check if the student is already enrolled in the course and is active
                        var existingEnrollment = await _courseRepo.GetEnrollmentByCourseAndAccount(courseId, accountId);
                        if (existingEnrollment != null && existingEnrollment.IsActive)
                        {
                            throw new InvalidOperationException("The student is already enrolled in the course.");
                        }

                        var enroll = new CourseOfAccount
                        {
                            Id = "CA" + Guid.NewGuid().ToString(),
                            AccountId = accountId,
                            CourseId = courseId,
                            IsActive = true,
                            CreateAt = DateTime.UtcNow,
                        };

                        await _courseRepo.Enroll(enroll);
                    }
                    else
                    {
                        throw new KeyNotFoundException("Cannot enroll in an inactive course.");
                    }
                }
                else
                {
                    throw new KeyNotFoundException("Cannot enroll in an inactive course.");
                }
            }
            catch (Exception ex)
            {
                // Handle or log the exception as needed
                throw new Exception(ex.Message);
            }
        }


        public async Task<ICollection<CourseOfAccoutDTO>> GetEnrollments(string courseId)
        {
            try
            {
                var isExist = await _courseRepo.GetByID<Course>(courseId);
                var course = await _courseRepo.GetEnrollments(courseId);
                if (isExist == null)
                {
                    throw new KeyNotFoundException("courseId is not exist");
                }

                var enrollMap = _mapper.Map<List<CourseOfAccoutDTO>>(course);
                return enrollMap;

            }
            catch (Exception ex)
            {
                throw new Exception($"error getting enrollments :{ex.Message}");
            }
        }

        public async Task<ICollection<GetCourseDTO>> GetAllCoursesPending()
        {
            try
            {
                var courses = await _courseRepo.GetAllCoursesPending();

                if (courses == null)
                {
                    return new List<GetCourseDTO>();
                }

                var courseDTOs = _mapper.Map<List<GetCourseDTO>>(courses);

                return courseDTOs;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving pending courses: {ex.Message}");

                throw;
            }
        }


        public async Task<Course> acceptCourse(CourseAcceptDTO courseAcceptDTO)
        {
            Course course = await _courseRepo.GetCourseById(courseAcceptDTO.CourseId);
            course.Status = Enum.RequestStatus.Accepted;
            return course;

        }

        public async Task<Course> rejectCourse(CourseRejectDTO courseRejectDTO)
        {
            Course course = await _courseRepo.GetCourseById(courseRejectDTO.CourseId);
            course.Status = Enum.RequestStatus.Rejected;
            course.ReasonReject = courseRejectDTO.ReasonReject;
            return course;
        }
        public async Task<ICollection<GetCourseLessonDTO>> GetCourseOrderSuccess(string accountId)
        {
            var result = new List<GetCourseLessonDTO>();

            try
            {
                // Lấy thông tin tài khoản
                var account = await _accountRepo.GetAccount(accountId);
                if (account == null)
                {
                    throw new Exception("Account not found");
                }

                // Lấy danh sách các đơn hàng đã đặt thành công của tài khoản
                var orders = await _orderRepo.GetSuccessfulOrdersByAccountId(accountId);
                if (orders == null || !orders.Any())
                {
                    throw new Exception("No successful orders found for this account");
                }

                // Lấy danh sách các khóa học từ các đơn hàng, sử dụng HashSet để tránh trùng lặp
                var coursesSet = new HashSet<Course>();
                foreach (var order in orders)
                {
                    var orderCourses = await _courseRepo.GetCoursesByOrderId(order.OrderId);
                    foreach (var course in orderCourses)
                    {
                        coursesSet.Add(course);
                    }
                }

                // Chuyển đổi HashSet thành List để dễ dàng làm việc
                var courses = coursesSet.ToList();

                // Lấy các bài học của từng khóa học và tránh trùng lặp bài học
                var courseLessons = new List<CourseDTO>();
                foreach (var course in courses)
                {
                    var lessons = await _courseRepo.GetLessonsByCourseId(course.Id);
                    var lessonDTOs = lessons.Distinct().Select(lesson => new LessonsDTO
                    {
                        LessonId = lesson.Id,
                        LessonName = lesson.LessonName,
                    }).ToList();

                    courseLessons.Add(new CourseDTO
                    {
                        CourseId = course.Id,
                        CourseName = course.CourseName,
                        CourseDescription = course.CourseDescription,
                        Lessons = lessonDTOs
                    });
                }

                result.Add(new GetCourseLessonDTO
                {
                    AccountId = accountId,
                    Courses = courseLessons
                });

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving course order success", ex);
            }
        }

        public async Task RejectCourse(string email, string subject, MessageDTO message)
        {
            try
            {
                var user = await _accountRepo.checkuser(email);
                if (user != null)
                {
                    var messageDto = message.message;
                    _email.SendEmailAsync(email, subject, messageDto);
                }
                else
                {
                    throw new Exception("Email is not dectected");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex.Message}");
                throw;
            }


        }


        public async Task UpdatePoster(IFormFile poster, string courseId)
        {
            try
            {
                var course = await _courseRepo.GetByID<Course>(courseId);
                if (course != null)
                {
                    var path = await _firebase.UploadImage(poster, "images", course.AccountId);
                    var path2 = await _firebase.GetImagePath(path, "images");
                    course.Poster = path2;
                    await _courseRepo.UpdateCourse(course);

                }
                else
                {
                    throw new KeyNotFoundException("courseId not found");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex.Message}");
                throw;
            }

        }

        public async Task<CourseOfAccount> GetStudentInfo(string accountId, string courseId)
        {
            try
            {
                var student = await _courseRepo.GetstudentAccount(accountId, courseId);
                if (student != null)
                {
                    return student;
                }
                else
                {
                    throw new KeyNotFoundException($"accountId not found {accountId} and  courseId not found {courseId}");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"error getting student info {ex.Message}");
                throw;
            }
        }

        public async Task<ICollection<CourseOfAccount>> GetStudentList(string courseId)
        {
            try
            {
                var studentList = await _courseRepo.GetStudentList(courseId);
                if (studentList != null)
                {

                    return studentList;
                }
                else
                {
                    throw new KeyNotFoundException("accountId is not exist");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"error getting list of students in course {courseId}");
                throw;

            }
        }

        public async Task<bool> GetIdCourseOrderSuccess(string accountId, string courseId)
        {
            try
            {
                // Lấy thông tin tài khoản
                var account = await _accountRepo.GetAccount(accountId);
                if (account == null)
                {
                    throw new Exception("Account not found");
                }

                // Lấy thông tin khóa học
                var course = await _courseRepo.GetByID<Course>(courseId);
                if (course == null)
                {
                    throw new Exception("Course not found");
                }

                // Kiểm tra đơn hàng đã thanh toán thành công
                var isPurchased = await _paymentRepo.HasSuccessfulPayment(accountId, courseId);
                return isPurchased;
            }
            catch (Exception ex)
            {
                // Handle exception (log it, rethrow it, etc.)
                throw new Exception("An error occurred while checking purchase status", ex);
            }
        }

        public async Task<ICollection<Course>> GetCourseByName(string name)
        {
            var courses = await _courseRepo.GetCourseByname(name);
            return courses;
        }

        public async Task<ICollection<GetCourseDTO>> GetListOfCourses()
        {

            try
            {
                var courses = await _courseRepo.GetCourseList();
                var courseDTOs = _mapper.Map<List<GetCourseDTO>>(courses);


                return courseDTOs;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error get course of account: {ex.Message}");
                throw;
            }
        }

        public async Task<ICollection<CourseOfAccoutDTO>> GetCourseEnrolled(string accountId)
        {
            try
            {
                var course = await _courseRepo.GetCourseEnrolled(accountId);

                var enrollMap = _mapper.Map<List<CourseOfAccoutDTO>>(course);
                return enrollMap;

            }
            catch (Exception ex)
            {
                throw new Exception($"error getting enrollments :{ex.Message}");
            }
        }
        public async Task<ICollection<GetCourseDTO>> GetCoursesByCategory(string categoryId)
        {

            try
            {
                var courses = await _courseRepo.GetCoursesByCategory(categoryId);
                var courseDTOs = _mapper.Map<List<GetCourseDTO>>(courses);


                return courseDTOs;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error get course by category: {ex.Message}");
                throw;
            }
        }

    }
}
