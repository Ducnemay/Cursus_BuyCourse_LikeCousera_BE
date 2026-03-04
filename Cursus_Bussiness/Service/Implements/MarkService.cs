using AutoMapper;
using Cursus.DTOs.AccountDTO;
using Cursus.Models;
using Cursus.Repositories.Interfaces;
using Cursus.Repositories.Services;
using Cursus_Api.Context;
using Cursus_Bussiness.Service.Interfaces;
using Cursus_Data.Models.DTOs.LessonDTO;
using Cursus_Data.Models.Entities;
using Cursus_Data.Repositories.Implements;
using Cursus_Data.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Bussiness.Service.Implements
{
    public class MarkService : IMarkService
    {
        
            private readonly IConfiguration _configuration;
            private readonly IMarkRepo _markRepo;
            private readonly ICourseRepo _courseRepo;
            private readonly IResponseRepo _responseRepo;
            private readonly ICourseOfAccountRepo _courseOfAccountRepo;
            private readonly ApplicationDbContext _context;
            private readonly IMapper _mapper;

        public MarkService(ApplicationDbContext context, IConfiguration configuration, IMarkRepo markRepo, IMapper mapper, ICourseOfAccountRepo courseOfAccountRepo, ICourseRepo courseRepo, IResponseRepo responseRepo)
            {
                _context = context;
                _configuration = configuration;
                _markRepo = markRepo;
                _courseOfAccountRepo = courseOfAccountRepo;
                _mapper = mapper;
                _courseRepo = courseRepo;
                _responseRepo = responseRepo;
            }

            public async Task<Mark> GetById(string id)
            {
                try
                {
                    var mark = await _markRepo.GetMark(id);
                    return mark;
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error retrieving mark with Id {id}: {ex.Message}", ex);
                }
            }

            public async Task<List<Mark>> GetAll()
            {
                try
                {
                    var mark = await _markRepo.GetAllMark();
                    return mark;
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error retrieving mark: {ex.Message}", ex);
                }
            }
        public async Task<Mark> Delete(string id)
        {
            try
            {
                var mark = await _markRepo.GetMark(id);
                mark.IsActive = false;
                mark.DeleteAt = DateTime.UtcNow;
                await _markRepo.UpdateMark(mark);
                return mark;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting mark with Id {id}: {ex.Message}", ex);
            }
        }

        public async Task<Mark> Enable(string id)
        {
            try
            {
                var mark = await _markRepo.GetMark(id);
                mark.IsActive = true;
                await _markRepo.UpdateMark(mark);
                return mark;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error enabling mark with Id {id}: {ex.Message}", ex);
            }
        }
        public async Task<Mark> Update(Mark updatedMark)
        {
            try
            {
                var mark = await _markRepo.GetMark(updatedMark.Id);
                if (mark == null)
                {
                    throw new ArgumentException($"Mark with Id {updatedMark.Id} not found.");
                }

                mark.Score = updatedMark.Score; // Update other properties as needed
                mark.UpdateAt = DateTime.UtcNow;
                await _markRepo.UpdateMark(mark);

                return mark;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating mark with Id {updatedMark.Id}: {ex.Message}", ex);
            }
        }
        public async Task<MarkDTO> Create(MarkDTO markDTO, string studentId, string id)
        {
            try
            {
                var student = await _courseOfAccountRepo.GetById(studentId);
                var quiz = await _courseRepo.GetQuizByQuizId(id);

                if (student != null && quiz != null)
                {
                    var mark = new Mark()
                    {
                        Id = "M" + Guid.NewGuid().ToString().Substring(0, 5),
                        StudentId = studentId,
                        QuizId = id,
                        IsActive = true,
                        CreateAt = DateTime.Now,
                        Score = markDTO.Score 
                    };

                    await _markRepo.CreateMark(mark);
                    var createdMarkDTO = _mapper.Map<MarkDTO>(mark); 
                    return createdMarkDTO;
                }
                else
                {
                    throw new ArgumentNullException("StudentId or quizId not found");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating mark: {ex.Message}", ex);
            }
        }
        public async Task<Mark> CalculateMark(string quizId, string studentId)
        {
            var question = await _courseRepo.GetQuestionsByID(quizId);
            int totalQuestion = question.Count;
            var sum = 0;
            try
            {
                var response = await _responseRepo.GetAllResponseByStudentIdAndQuizId(studentId, quizId);
                if (response != null)
                {
                    foreach (var answer in response)
                    {
                        var correct = await _courseRepo.GetAnswerByAnswerId(answer.AnswerId);
                        if (correct != null && correct.True_False == true)
                        {
                            sum = sum + 1;
                        }
                    }
                }
                decimal score = ((decimal)sum / totalQuestion) * 10;

                var mark = new Mark
                {
                    Id = "M" + Guid.NewGuid().ToString().Substring(0, 5),
                    QuizId = quizId,
                    StudentId = studentId,
                    Score =score,
                    IsActive = true,
                    CreateAt = DateTime.Now
                };
                await _markRepo.CreateMark(mark);
                return mark;
            }
            catch (Exception ex)
            {
                // Log the exception or handle it
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; // Optionally rethrow the exception if needed
            }
        }

        public async Task<Mark> CheckMark(string accountId, string quizId)
        {
            try
            {
                var mark = await _markRepo.CheckMark(accountId, quizId);
                if (mark != null)
                {
                    return mark;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
              
                Console.WriteLine($"An error occurred while checking the mark: {ex.Message}");
                throw; 
            }
        }

    }

}

