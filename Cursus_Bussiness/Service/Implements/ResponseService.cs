using AutoMapper;
using Cursus.DTOs.AccountDTO;
using Cursus.Models;
using Cursus.Repositories.Interfaces;
using Cursus.Repositories.Services;
using Cursus_Api.Context;
using Cursus_Bussiness.Service.Interfaces;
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
    public class ResponseService : IResponseService
    {

        private readonly IConfiguration _configuration;
        private readonly IResponseRepo _responseRepo;
        private readonly ICourseRepo _courseRepo;
        private readonly ICourseOfAccountRepo _courseOfAccountRepo;
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _context;

        public ResponseService(ApplicationDbContext context, IConfiguration configuration, IResponseRepo responseRepo, ICourseRepo courseRepo, ICourseOfAccountRepo courseOfAccountRepo, IMapper mapper)
        {
            _context = context;
            _configuration = configuration;
            _responseRepo = responseRepo;
            _courseRepo = courseRepo;
            _courseOfAccountRepo = courseOfAccountRepo;
            _mapper = mapper;
        }

        public async Task<Response> GetById(string id)
        {
            try
            {
                var response = await _responseRepo.GetResponse(id);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving response with Id {id}: {ex.Message}", ex);
            }
        }

        public async Task<List<Response>> GetAll()
        {
            try
            {
                var response = await _responseRepo.GetAllResponse();
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving response: {ex.Message}", ex);
            }
        }
        public async Task<Response> Delete(string id)
        {
            try
            {
                var response = await _responseRepo.GetResponse(id);
                response.IsActive = false;
                response.DeleteAt = DateTime.UtcNow;
                await _responseRepo.UpdateResponse(response);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting response with Id {id}: {ex.Message}", ex);
            }
        }

        public async Task<Response> Enable(string id)
        {
            try
            {
                var response = await _responseRepo.GetResponse(id);
                response.IsActive = true;
                await _responseRepo.UpdateResponse(response);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error enabling response with Id {id}: {ex.Message}", ex);
            }
        }
       
        public async Task<ResponseDTO> Create( string studentId, string questionId, string answerId,string quizId)
        {
            try
            {
                var student = await _courseOfAccountRepo.GetById(studentId);
                var question = await _courseRepo.GetQuestionByQuestionId(questionId);
                var answer = await _courseRepo.GetAnswerByAnswerId(answerId);
                var quiz=await _courseRepo.GetByID<Quiz>(quizId);
                 

                if (student != null && question != null && answer !=null&&quiz!=null)
                {
                    var response = new Response()
                    {
                        Id = "R" + Guid.NewGuid().ToString().Substring(0, 5),
                        StudentId = studentId,
                        QuestionId = questionId,
                        AnswerId = answerId,
                        QuizId=quizId,
                        IsActive = true,
                        CreateAt = DateTime.Now,
                    };

                    await _responseRepo.CreateResponse(response);
                    var createdResponseDTO = _mapper.Map<ResponseDTO>(response);
                    return createdResponseDTO;
                }
                else
                {
                    throw new ArgumentNullException("StudentId or questionId or answerId not found");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating response: {ex.Message}", ex);
            }
        }
    }
}

